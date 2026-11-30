using System;
using System.Globalization;
using System.IO;
using System.ServiceModel;
using System.Text;
using System.Web;
using System.Web.Caching;
using System.Web.Security;
using System.Web.UI.WebControls;
using PattyPartyTryIt.Components;
using PattyPartyTryIt.Proxies;
// Alias: System.Web.UI.WebControls also has a MenuItem class (for menu controls).
using MenuItem = PattyPartyTryIt.Proxies.MenuItem;

namespace PattyPartyTryIt.Member
{
    /// <summary>
    /// Member page (Assignment 6). Only logged-in users reach it: Web.config denies anonymous users,
    /// and Forms authentication redirects them to Member/Login.aspx.
    ///
    /// Aarav Neogy: page protection, welcome message and log out.
    /// Dennis Gibson: the member features below, which integrate the local components and services:
    ///   - Ordering through the OrderService (SOAP); the cart id lives in the profile cookie   [service, cookie]
    ///   - Delivery weather for the zip code through Weather5day (REST)                         [service]
    ///   - Order history: each placed order id is appended to the member in Member.xml          [XML modify]
    ///   - Change password: checks the current password and saves a new PattyCrypto hash        [XML modify, DLL]
    ///   - Restaurant hotline shown as a vanity number from Number2Words (SOAP)                [service]
    /// </summary>
    public partial class MemberPage : System.Web.UI.Page
    {
        /// <summary>Phone number shown as the restaurant hotline (1-800-PATTY-PARTY).</summary>
        private const string HotlineNumber = "18007288972789";

        /// <summary>
        /// Shows the welcome and hotline. For member accounts, also loads the cart, menu and order history.
        /// </summary>
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                return;
            }

            lblUsername.Text = HttpUtility.HtmlEncode(User.Identity.Name);
            ShowHotline();

            // Staff accounts can open this page too (any logged-in user), but the member features
            // need an entry in Member.xml.
            bool isMember;
            try
            {
                isMember = MemberAccountStore.ForApp().Exists(User.Identity.Name);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is System.Xml.XmlException || ex is InvalidDataException)
            {
                isMember = false;
                lblNotMember.Text = "Member.xml could not be read: " + HttpUtility.HtmlEncode(ex.Message);
            }
            pnlMember.Visible = isMember;
            lblNotMember.Visible = !isMember;
            if (!isMember)
            {
                return;
            }

            ShowCart(null);
            LoadMenu(); // after ShowCart, so a menu error message is not overwritten by the cart summary
            ShowOrderHistory();
        }

        /// <summary>Signs the user out and returns to the Default page.</summary>
        protected void btnLogout_Click(object sender, EventArgs e)
        {
            FormsAuthentication.SignOut();
            Response.Redirect("../Default.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }

        // ============================== Change password (Member.xml) ==============================

        /// <summary>Changes the password: checks the current one, then saves the new hash in Member.xml.</summary>
        protected void btnChangePassword_Click(object sender, EventArgs e)
        {
            lblPasswordResult.Visible = true;
            if (txtNew.Text != txtNewConfirm.Text)
            {
                lblPasswordResult.Text = "The new passwords do not match.";
                return;
            }

            string problem;
            try
            {
                problem = MemberAccountStore.ForApp().ChangePassword(User.Identity.Name, txtCurrent.Text, txtNew.Text);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is System.Xml.XmlException || ex is InvalidDataException)
            {
                problem = "Member.xml could not be updated: " + ex.Message;
            }

            lblPasswordResult.Text = problem == null
                ? "Your password was changed. Use the new password next time you log in."
                : HttpUtility.HtmlEncode(problem);
        }

        // ============================== Order history (Member.xml) ==============================

        /// <summary>Fills the order history list from Member.xml (newest first).</summary>
        private void ShowOrderHistory()
        {
            ddlOrders.Items.Clear();
            foreach (string orderId in MemberAccountStore.ForApp().GetOrderIds(User.Identity.Name))
            {
                ddlOrders.Items.Add(orderId);
            }
            bool hasOrders = ddlOrders.Items.Count > 0;
            ddlOrders.Visible = hasOrders;
            btnViewOrder.Visible = hasOrders;
            lblNoOrders.Visible = !hasOrders;
        }

        // ============================== Ordering (OrderService + profile cookie) ==============================

        /// <summary>Loads the menu into the drop-down list (OrderService.GetMenu).</summary>
        private void LoadMenu()
        {
            var client = new OrderServiceClient();
            try
            {
                MenuItem[] menu = client.GetMenu();
                client.Close();
                ddlItem.Items.Clear();
                foreach (MenuItem item in menu)
                {
                    string text = item.Name + " (" + Money(item.Price) + (item.AllowsToppings ? ", toppings OK" : "") + ")";
                    ddlItem.Items.Add(new ListItem(text, item.ItemId.ToString(CultureInfo.InvariantCulture)));
                }
            }
            catch (Exception ex)
            {
                client.Abort();
                lblCart.Text = ServiceError("GetMenu", ex);
            }
        }

        /// <summary>Adds the selected item to the cart, creating a cart first if the member has none.</summary>
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            int itemId, quantity;
            if (!int.TryParse(ddlItem.SelectedValue, out itemId))
            {
                lblCart.Text = "The menu could not be loaded, so no item can be added.";
                return;
            }
            if (!int.TryParse(txtQuantity.Text.Trim(), out quantity))
            {
                lblCart.Text = "Quantity must be a whole number.";
                return;
            }

            var client = new OrderServiceClient();
            try
            {
                string cartId = CurrentCartId(client, false);
                CartSummary cart = client.AddToCart(cartId, itemId, quantity, txtToppings.Text);

                // The saved cart may be gone (for example after an order was placed elsewhere): start a new one once.
                if (!cart.Success && cart.Message != null && cart.Message.Contains("was not found"))
                {
                    cartId = CurrentCartId(client, true);
                    cart = client.AddToCart(cartId, itemId, quantity, txtToppings.Text);
                }
                client.Close();
                ShowCart(cart);
            }
            catch (Exception ex)
            {
                client.Abort();
                lblCart.Text = ServiceError("AddToCart", ex);
            }
        }

        /// <summary>Removes one cart line when its Remove link is clicked.</summary>
        protected void gvCart_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "RemoveLine")
            {
                return;
            }

            int rowIndex = Convert.ToInt32(e.CommandArgument, CultureInfo.InvariantCulture);
            int lineId = (int)gvCart.DataKeys[rowIndex].Value;
            var client = new OrderServiceClient();
            try
            {
                CartSummary cart = client.RemoveFromCart(CartIdFromCookie(), lineId);
                client.Close();
                ShowCart(cart);
            }
            catch (Exception ex)
            {
                client.Abort();
                lblCart.Text = ServiceError("RemoveFromCart", ex);
            }
        }

        /// <summary>
        /// Shows a cart. If no cart is given, the cart saved in the profile cookie is loaded from the service.
        /// </summary>
        private void ShowCart(CartSummary cart)
        {
            if (cart == null)
            {
                string cartId = CartIdFromCookie();
                if (cartId.Length == 0)
                {
                    BindCart(null, "Your cart is empty.");
                    return;
                }

                var client = new OrderServiceClient();
                try
                {
                    cart = client.ViewCart(cartId);
                    client.Close();
                }
                catch (Exception ex)
                {
                    client.Abort();
                    BindCart(null, ServiceError("ViewCart", ex));
                    return;
                }
            }

            if (!cart.Success)
            {
                // The service rejected the request (bad item, quantity or topping) and returns no lines,
                // so reload the real cart and show the reason above it.
                string error = HttpUtility.HtmlEncode(cart.Message);
                CartSummary current = TryViewCart();
                if (current != null && current.Success)
                {
                    BindCart(current.Lines, error + "<br />" + CartText(current));
                }
                else
                {
                    BindCart(null, error);
                }
                return;
            }

            BindCart(cart.Lines, CartText(cart));
        }

        /// <summary>Loads the cart saved in the cookie, or returns null if there is none or the call fails.</summary>
        private CartSummary TryViewCart()
        {
            string cartId = CartIdFromCookie();
            if (cartId.Length == 0)
            {
                return null;
            }

            var client = new OrderServiceClient();
            try
            {
                CartSummary cart = client.ViewCart(cartId);
                client.Close();
                return cart;
            }
            catch (Exception)
            {
                client.Abort();
                return null;
            }
        }

        /// <summary>One-line cart summary, e.g. "2 item(s) in cart 1A2B3C4D. Subtotal $17.48."</summary>
        private static string CartText(CartSummary cart)
        {
            return cart.ItemCount == 0
                ? "Your cart is empty."
                : cart.ItemCount + " item(s) in cart " + HttpUtility.HtmlEncode(cart.CartId) + ". Subtotal " + Money(cart.Subtotal) + ".";
        }

        /// <summary>Binds cart lines to the grid and sets the summary text.</summary>
        private void BindCart(CartLine[] lines, string message)
        {
            lblCart.Text = message;
            gvCart.DataSource = lines ?? new CartLine[0];
            gvCart.DataBind();
        }

        /// <summary>Shows the 5-day delivery outlook for the zip code (Weather5day REST service).</summary>
        protected void btnWeather_Click(object sender, EventArgs e)
        {
            lblCheckout.Visible = true;
            string baseUrl = System.Configuration.ConfigurationManager.AppSettings["WeatherServiceBaseUrl"];
            try
            {
                string[] days = WeatherRestClient.GetForecast(WeatherRestClient.BuildUrl(baseUrl, txtZip.Text.Trim()));
                var sb = new StringBuilder("Delivery weather for " + HttpUtility.HtmlEncode(txtZip.Text.Trim()) + ":<br />");
                foreach (string day in days)
                {
                    sb.Append(HttpUtility.HtmlEncode(day)).Append("<br />");
                }
                lblCheckout.Text = days.Length == 0 ? "No forecast returned." : sb.ToString();
            }
            catch (Exception ex)
            {
                lblCheckout.Text = ServiceError("Weather5day", ex);
            }
        }

        /// <summary>
        /// Places the order with the member's name and zip, records the order id in Member.xml,
        /// and clears the cart id from the cookie so the next order starts a new cart.
        /// </summary>
        protected void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            lblCheckout.Visible = true;
            string cartId = CartIdFromCookie();
            if (cartId.Length == 0)
            {
                lblCheckout.Text = "Your cart is empty. Add an item first.";
                return;
            }

            // Customer name: the name saved in the profile cookie, or the username.
            UserProfile profile = ProfileCookie.Load(Request);
            string customerName = profile != null && !string.IsNullOrEmpty(profile.Name) ? profile.Name : User.Identity.Name;

            var client = new OrderServiceClient();
            try
            {
                OrderReceipt receipt = client.PlaceOrder(cartId, customerName, txtZip.Text.Trim());
                client.Close();
                if (!receipt.Success)
                {
                    lblCheckout.Text = HttpUtility.HtmlEncode(receipt.Message);
                    return;
                }

                // Save the order in the member's history (XML modify) and forget the closed cart.
                MemberAccountStore.ForApp().AddOrder(User.Identity.Name, receipt.OrderId);
                ProfileCookie.SaveCartId(Request, Response, "");

                lblCheckout.Text = FormatReceipt(receipt);
                BindCart(null, "Your cart is empty.");
                ShowOrderHistory(); // refresh the order history list
            }
            catch (Exception ex)
            {
                client.Abort();
                lblCheckout.Text = ServiceError("PlaceOrder", ex);
            }
        }

        /// <summary>Shows one past order (OrderService.GetOrder).</summary>
        protected void btnViewOrder_Click(object sender, EventArgs e)
        {
            lblOrderDetails.Visible = true;
            var client = new OrderServiceClient();
            try
            {
                OrderReceipt receipt = client.GetOrder(ddlOrders.SelectedValue);
                client.Close();
                lblOrderDetails.Text = receipt.Success ? FormatReceipt(receipt) : HttpUtility.HtmlEncode(receipt.Message);
            }
            catch (Exception ex)
            {
                client.Abort();
                lblOrderDetails.Text = ServiceError("GetOrder", ex);
            }
        }

        // ============================== Hotline (Number2Words) ==============================

        /// <summary>
        /// Shows the hotline as a vanity number. The result is cached for an hour so the
        /// service is not called on every page view.
        /// </summary>
        private void ShowHotline()
        {
            string hotline = Cache["PattyHotline"] as string;
            if (hotline == null)
            {
                var client = new Number2WordsClient();
                try
                {
                    hotline = client.Number2Words(HotlineNumber);
                    client.Close();
                    Cache.Insert("PattyHotline", hotline, null, DateTime.Now.AddHours(1), Cache.NoSlidingExpiration);
                }
                catch (Exception)
                {
                    client.Abort();
                    hotline = "1-800-728-897-2789"; // service unavailable: show the plain number
                }
            }
            lblHotline.Text = HttpUtility.HtmlEncode(hotline);
        }

        // ============================== Helpers ==============================

        /// <summary>Cart id saved in the profile cookie, or "" if none.</summary>
        private string CartIdFromCookie()
        {
            UserProfile profile = ProfileCookie.Load(Request);
            return profile == null || profile.CartId == null ? "" : profile.CartId.Trim();
        }

        /// <summary>
        /// Returns the member's cart id, creating a new cart (and saving its id in the cookie)
        /// when there is none or when forceNew is true.
        /// </summary>
        private string CurrentCartId(OrderServiceClient client, bool forceNew)
        {
            string cartId = forceNew ? "" : CartIdFromCookie();
            if (cartId.Length == 0)
            {
                cartId = client.CreateCart();
                ProfileCookie.SaveCartId(Request, Response, cartId);
            }
            return cartId;
        }

        /// <summary>Formats a receipt as HTML lines.</summary>
        private static string FormatReceipt(OrderReceipt receipt)
        {
            var sb = new StringBuilder();
            sb.Append(HttpUtility.HtmlEncode(receipt.Message)).Append("<br />");
            sb.Append("Order <b>").Append(HttpUtility.HtmlEncode(receipt.OrderId)).Append("</b>, placed ")
              .Append(HttpUtility.HtmlEncode(receipt.PlacedAt)).Append(", deliver to ")
              .Append(HttpUtility.HtmlEncode(receipt.DeliveryZip)).Append("<br />");
            foreach (CartLine line in receipt.Lines ?? new CartLine[0])
            {
                sb.Append(line.Quantity).Append(" x ").Append(HttpUtility.HtmlEncode(line.Name));
                if (!string.IsNullOrEmpty(line.Toppings))
                {
                    sb.Append(" (").Append(HttpUtility.HtmlEncode(line.Toppings)).Append(")");
                }
                sb.Append(" = ").Append(Money(line.LineTotal)).Append("<br />");
            }
            sb.Append("Subtotal ").Append(Money(receipt.Subtotal))
              .Append(" + Tax ").Append(Money(receipt.Tax))
              .Append(" + Delivery ").Append(Money(receipt.DeliveryFee))
              .Append(" = <b>Total ").Append(Money(receipt.Total)).Append("</b>");
            return sb.ToString();
        }

        /// <summary>Formats a dollar amount, e.g. $12.50.</summary>
        private static string Money(decimal value)
        {
            return value.ToString("C", CultureInfo.GetCultureInfo("en-US"));
        }

        /// <summary>Builds a readable message when a service call fails.</summary>
        private static string ServiceError(string operation, Exception ex)
        {
            string hint = ex is EndpointNotFoundException || ex is System.Net.WebException
                ? " The service may be offline; please try again later."
                : "";
            return "Error calling " + operation + ": " + HttpUtility.HtmlEncode(ex.Message) + hint;
        }
    }
}
