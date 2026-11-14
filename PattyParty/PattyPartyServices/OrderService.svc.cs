using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace PattyPartyServices
{
    /// <summary>
    /// Implementation of the stateful Order service.
    ///
    /// Data management layer:
    ///   App_Data/menu.xml    menu items and toppings (read only)
    ///   App_Data/orders.xml  open carts and placed orders (read/write, created on first use)
    ///
    /// orders.xml layout:
    ///   &lt;OrderData nextOrderNumber="1001"&gt;
    ///     &lt;Carts&gt;  &lt;Cart id="..." created="..." nextLineId="2"&gt; &lt;Line .../&gt; &lt;/Cart&gt; &lt;/Carts&gt;
    ///     &lt;Orders&gt; &lt;Order id="PP-1001" ...&gt; &lt;Line .../&gt; &lt;/Order&gt; &lt;/Orders&gt;
    ///   &lt;/OrderData&gt;
    ///
    /// Every read-modify-write of orders.xml happens inside one lock so concurrent requests
    /// cannot overwrite each other's changes.
    /// </summary>
    public class OrderService : IOrderService
    {
        /// <summary>Combined Arizona + Maricopa County + Phoenix sales tax rate.</summary>
        public const decimal TaxRate = 0.086m;

        /// <summary>Delivery fee for small orders.</summary>
        public const decimal DeliveryFee = 3.99m;

        /// <summary>Orders with a subtotal at or above this amount get free delivery.</summary>
        public const decimal FreeDeliveryMinimum = 35.00m;

        /// <summary>Largest quantity allowed for one line.</summary>
        private const int MaxQuantity = 20;

        /// <summary>Zip code prefixes inside the Phoenix metro delivery area.</summary>
        private static readonly string[] DeliveryZipPrefixes = { "850", "852", "853" };

        /// <summary>Lock that protects orders.xml.</summary>
        private static readonly object StoreLock = new object();

        // ===================== Catalog operations =====================

        /// <summary>Returns every menu item from menu.xml.</summary>
        public MenuItem[] GetMenu()
        {
            return LoadMenu().Values.OrderBy(m => m.ItemId).ToArray();
        }

        /// <summary>Returns every topping from menu.xml.</summary>
        public Topping[] GetToppings()
        {
            return LoadToppings().ToArray();
        }

        // ===================== Cart operations =====================

        /// <summary>Creates an empty cart and saves it to orders.xml.</summary>
        /// <returns>New 8-character cart id.</returns>
        public string CreateCart()
        {
            string cartId = Guid.NewGuid().ToString("N").Substring(0, 8).ToUpperInvariant();
            lock (StoreLock)
            {
                XDocument doc = LoadStore();
                doc.Root.Element("Carts").Add(new XElement("Cart",
                    new XAttribute("id", cartId),
                    new XAttribute("created", DateTime.Now.ToString("s", CultureInfo.InvariantCulture)),
                    new XAttribute("nextLineId", 1)));
                SaveStore(doc);
            }
            return cartId;
        }

        /// <summary>
        /// Validates the item, quantity and toppings, prices the line, and appends it to the cart.
        /// </summary>
        public CartSummary AddToCart(string cartId, int itemId, int quantity, string toppings)
        {
            // Validate the menu item.
            MenuItem item;
            if (!LoadMenu().TryGetValue(itemId, out item))
            {
                return Fail(cartId, "Menu item " + itemId + " does not exist. Call GetMenu to see valid ids.");
            }

            // Validate the quantity.
            if (quantity < 1 || quantity > MaxQuantity)
            {
                return Fail(cartId, "Quantity must be between 1 and " + MaxQuantity + ".");
            }

            // Validate and price the toppings.
            List<Topping> chosen;
            string toppingError;
            if (!ParseToppings(toppings, item, out chosen, out toppingError))
            {
                return Fail(cartId, toppingError);
            }

            decimal unitPrice = item.Price + chosen.Sum(t => t.Price);
            string toppingText = string.Join(", ", chosen.Select(t => t.Name));

            lock (StoreLock)
            {
                XDocument doc = LoadStore();
                XElement cart = FindCart(doc, cartId);
                if (cart == null)
                {
                    return Fail(cartId, "Cart " + cartId + " was not found. Call CreateCart first.");
                }

                // Give the line the next line id for this cart.
                int lineId = (int)cart.Attribute("nextLineId");
                cart.SetAttributeValue("nextLineId", lineId + 1);
                cart.Add(LineToXml(new CartLine
                {
                    LineId = lineId,
                    ItemId = item.ItemId,
                    Name = item.Name,
                    Toppings = toppingText,
                    Quantity = quantity,
                    UnitPrice = unitPrice,
                    LineTotal = Money(unitPrice * quantity)
                }));
                SaveStore(doc);

                return BuildSummary(cart, "Added " + quantity + " x " + item.Name +
                    (toppingText.Length > 0 ? " (" + toppingText + ")" : "") + ".");
            }
        }

        /// <summary>Removes the line with the given line id from the cart.</summary>
        public CartSummary RemoveFromCart(string cartId, int lineId)
        {
            lock (StoreLock)
            {
                XDocument doc = LoadStore();
                XElement cart = FindCart(doc, cartId);
                if (cart == null)
                {
                    return Fail(cartId, "Cart " + cartId + " was not found.");
                }

                XElement line = cart.Elements("Line").FirstOrDefault(l => (int)l.Attribute("lineId") == lineId);
                if (line == null)
                {
                    return Fail(cartId, "Line " + lineId + " is not in cart " + cartId + ".");
                }

                string name = (string)line.Attribute("name");
                line.Remove();
                SaveStore(doc);
                return BuildSummary(cart, "Removed line " + lineId + " (" + name + ").");
            }
        }

        /// <summary>Returns the current contents of the cart.</summary>
        public CartSummary ViewCart(string cartId)
        {
            lock (StoreLock)
            {
                XElement cart = FindCart(LoadStore(), cartId);
                if (cart == null)
                {
                    return Fail(cartId, "Cart " + cartId + " was not found.");
                }
                bool empty = !cart.Elements("Line").Any();
                return BuildSummary(cart, empty ? "The cart is empty." : "Cart loaded.");
            }
        }

        // ===================== Order operations =====================

        /// <summary>
        /// Converts the cart into an order: checks the inputs and delivery area, computes tax,
        /// delivery fee and total, stores the order, and removes the cart.
        /// </summary>
        public OrderReceipt PlaceOrder(string cartId, string customerName, string deliveryZip)
        {
            customerName = (customerName ?? "").Trim();
            deliveryZip = (deliveryZip ?? "").Trim();

            if (customerName.Length == 0)
            {
                return FailOrder("Please enter a customer name.");
            }
            if (!Regex.IsMatch(deliveryZip, @"^\d{5}$"))
            {
                return FailOrder("Delivery zip must be 5 digits.");
            }
            if (!DeliveryZipPrefixes.Any(p => deliveryZip.StartsWith(p, StringComparison.Ordinal)))
            {
                return FailOrder("Sorry, " + deliveryZip + " is outside our Phoenix-area delivery zone (850xx, 852xx, 853xx).");
            }

            lock (StoreLock)
            {
                XDocument doc = LoadStore();
                XElement cart = FindCart(doc, cartId);
                if (cart == null)
                {
                    return FailOrder("Cart " + cartId + " was not found.");
                }

                List<CartLine> lines = cart.Elements("Line").Select(LineFromXml).ToList();
                if (lines.Count == 0)
                {
                    return FailOrder("Cart " + cartId + " is empty. Add items before placing an order.");
                }

                // Price the order.
                decimal subtotal = Money(lines.Sum(l => l.LineTotal));
                decimal tax = Money(subtotal * TaxRate);
                decimal delivery = subtotal >= FreeDeliveryMinimum ? 0m : DeliveryFee;
                decimal total = subtotal + tax + delivery;

                // Assign the next order number.
                XAttribute counter = doc.Root.Attribute("nextOrderNumber");
                int orderNumber = (int)counter;
                counter.Value = (orderNumber + 1).ToString(CultureInfo.InvariantCulture);

                var receipt = new OrderReceipt
                {
                    Success = true,
                    OrderId = "PP-" + orderNumber,
                    CustomerName = customerName,
                    DeliveryZip = deliveryZip,
                    Lines = lines.ToArray(),
                    Subtotal = subtotal,
                    Tax = tax,
                    DeliveryFee = delivery,
                    Total = total,
                    PlacedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)
                };
                receipt.Message = "Thanks " + customerName + "! Order " + receipt.OrderId + " is on its way to " + deliveryZip +
                                  (delivery == 0m ? " with free delivery." : ".");

                // Save the order and close the cart.
                XElement order = new XElement("Order",
                    new XAttribute("id", receipt.OrderId),
                    new XAttribute("customer", receipt.CustomerName),
                    new XAttribute("zip", receipt.DeliveryZip),
                    new XAttribute("placedAt", receipt.PlacedAt),
                    new XAttribute("subtotal", MoneyText(subtotal)),
                    new XAttribute("tax", MoneyText(tax)),
                    new XAttribute("deliveryFee", MoneyText(delivery)),
                    new XAttribute("total", MoneyText(total)));
                foreach (CartLine line in lines)
                {
                    order.Add(LineToXml(line));
                }
                doc.Root.Element("Orders").Add(order);
                cart.Remove();
                SaveStore(doc);

                return receipt;
            }
        }

        /// <summary>Reads a placed order back from orders.xml.</summary>
        public OrderReceipt GetOrder(string orderId)
        {
            orderId = (orderId ?? "").Trim().ToUpperInvariant();
            lock (StoreLock)
            {
                XElement order = LoadStore().Root.Element("Orders").Elements("Order")
                    .FirstOrDefault(o => (string)o.Attribute("id") == orderId);
                if (order == null)
                {
                    return FailOrder("Order " + orderId + " was not found.");
                }

                return new OrderReceipt
                {
                    Success = true,
                    Message = "Order found.",
                    OrderId = orderId,
                    CustomerName = (string)order.Attribute("customer"),
                    DeliveryZip = (string)order.Attribute("zip"),
                    PlacedAt = (string)order.Attribute("placedAt"),
                    Lines = order.Elements("Line").Select(LineFromXml).ToArray(),
                    Subtotal = ParseMoney((string)order.Attribute("subtotal")),
                    Tax = ParseMoney((string)order.Attribute("tax")),
                    DeliveryFee = ParseMoney((string)order.Attribute("deliveryFee")),
                    Total = ParseMoney((string)order.Attribute("total"))
                };
            }
        }

        // ===================== Helpers =====================

        /// <summary>
        /// Splits a comma-separated topping list, matches each name to menu.xml (case-insensitive),
        /// removes duplicates, and checks that the item accepts toppings.
        /// </summary>
        /// <returns>False with an error message if a topping is unknown or not allowed.</returns>
        private static bool ParseToppings(string toppings, MenuItem item, out List<Topping> chosen, out string error)
        {
            chosen = new List<Topping>();
            error = null;

            string[] names = (toppings ?? "")
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(t => t.Trim())
                .Where(t => t.Length > 0)
                .ToArray();
            if (names.Length == 0)
            {
                return true; // no toppings is fine
            }

            if (!item.AllowsToppings)
            {
                error = item.Name + " does not take toppings.";
                return false;
            }

            List<Topping> all = LoadToppings();
            foreach (string name in names)
            {
                Topping match = all.FirstOrDefault(t => string.Equals(t.Name, name, StringComparison.OrdinalIgnoreCase));
                if (match == null)
                {
                    error = "Unknown topping \"" + name + "\". Valid toppings: " + string.Join(", ", all.Select(t => t.Name)) + ".";
                    return false;
                }
                if (!chosen.Contains(match))
                {
                    chosen.Add(match);
                }
            }
            return true;
        }

        /// <summary>Reads menu items from menu.xml, keyed by item id.</summary>
        private static Dictionary<int, MenuItem> LoadMenu()
        {
            XDocument doc = XDocument.Load(ServiceCommon.DataFile("menu.xml"));
            return doc.Root.Element("Items").Elements("Item")
                .Select(e => new MenuItem
                {
                    ItemId = (int)e.Attribute("id"),
                    Name = (string)e.Attribute("name"),
                    Category = (string)e.Attribute("category"),
                    Price = ParseMoney((string)e.Attribute("price")),
                    Description = (string)e.Attribute("description"),
                    AllowsToppings = (bool)e.Attribute("toppings")
                })
                .ToDictionary(m => m.ItemId);
        }

        /// <summary>Reads toppings from menu.xml.</summary>
        private static List<Topping> LoadToppings()
        {
            XDocument doc = XDocument.Load(ServiceCommon.DataFile("menu.xml"));
            return doc.Root.Element("Toppings").Elements("Topping")
                .Select(e => new Topping
                {
                    Name = (string)e.Attribute("name"),
                    Price = ParseMoney((string)e.Attribute("price"))
                })
                .ToList();
        }

        /// <summary>Loads orders.xml, creating an empty store the first time.</summary>
        private static XDocument LoadStore()
        {
            string path = ServiceCommon.DataFile("orders.xml");
            if (!File.Exists(path))
            {
                return new XDocument(new XElement("OrderData",
                    new XAttribute("nextOrderNumber", 1001),
                    new XElement("Carts"),
                    new XElement("Orders")));
            }
            return XDocument.Load(path);
        }

        /// <summary>Writes orders.xml back to disk.</summary>
        private static void SaveStore(XDocument doc)
        {
            string path = ServiceCommon.DataFile("orders.xml");
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            doc.Save(path);
        }

        /// <summary>Finds a cart element by id (case-insensitive), or null.</summary>
        private static XElement FindCart(XDocument doc, string cartId)
        {
            string id = (cartId ?? "").Trim().ToUpperInvariant();
            return doc.Root.Element("Carts").Elements("Cart").FirstOrDefault(c => (string)c.Attribute("id") == id);
        }

        /// <summary>Builds a successful CartSummary from a cart element.</summary>
        private static CartSummary BuildSummary(XElement cart, string message)
        {
            CartLine[] lines = cart.Elements("Line").Select(LineFromXml).ToArray();
            return new CartSummary
            {
                Success = true,
                Message = message,
                CartId = (string)cart.Attribute("id"),
                Lines = lines,
                ItemCount = lines.Sum(l => l.Quantity),
                Subtotal = Money(lines.Sum(l => l.LineTotal))
            };
        }

        /// <summary>Builds a failed CartSummary with an empty line list.</summary>
        private static CartSummary Fail(string cartId, string message)
        {
            return new CartSummary { Success = false, Message = message, CartId = cartId, Lines = new CartLine[0] };
        }

        /// <summary>Builds a failed OrderReceipt with an empty line list.</summary>
        private static OrderReceipt FailOrder(string message)
        {
            return new OrderReceipt { Success = false, Message = message, Lines = new CartLine[0] };
        }

        /// <summary>Serializes a cart line to an XML element.</summary>
        private static XElement LineToXml(CartLine line)
        {
            return new XElement("Line",
                new XAttribute("lineId", line.LineId),
                new XAttribute("itemId", line.ItemId),
                new XAttribute("name", line.Name),
                new XAttribute("toppings", line.Toppings ?? ""),
                new XAttribute("quantity", line.Quantity),
                new XAttribute("unitPrice", MoneyText(line.UnitPrice)),
                new XAttribute("lineTotal", MoneyText(line.LineTotal)));
        }

        /// <summary>Reads a cart line from an XML element.</summary>
        private static CartLine LineFromXml(XElement e)
        {
            return new CartLine
            {
                LineId = (int)e.Attribute("lineId"),
                ItemId = (int)e.Attribute("itemId"),
                Name = (string)e.Attribute("name"),
                Toppings = (string)e.Attribute("toppings"),
                Quantity = (int)e.Attribute("quantity"),
                UnitPrice = ParseMoney((string)e.Attribute("unitPrice")),
                LineTotal = ParseMoney((string)e.Attribute("lineTotal"))
            };
        }

        /// <summary>Rounds to cents (half away from zero, like a cash register).</summary>
        private static decimal Money(decimal value)
        {
            return Math.Round(value, 2, MidpointRounding.AwayFromZero);
        }

        /// <summary>Formats money for storage, independent of the server's culture.</summary>
        private static string MoneyText(decimal value)
        {
            return value.ToString("0.00", CultureInfo.InvariantCulture);
        }

        /// <summary>Parses money stored with MoneyText.</summary>
        private static decimal ParseMoney(string text)
        {
            return decimal.Parse(text, NumberStyles.Number, CultureInfo.InvariantCulture);
        }
    }
}
