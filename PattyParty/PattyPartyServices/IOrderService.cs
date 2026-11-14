using System.Runtime.Serialization;
using System.ServiceModel;

namespace PattyPartyServices
{
    /// <summary>
    /// ELECTIVE SERVICE (WSDL / SOAP, challenging: stateful): Patty Party Order service.
    /// Provides the menu catalog, a shopping cart that customers can add to and remove from,
    /// and order placement with tax and delivery fee. State (carts and orders) is kept in
    /// App_Data/orders.xml, and the menu catalog is read from App_Data/menu.xml.
    /// No database is used, as the assignment requires.
    /// </summary>
    [ServiceContract(Namespace = ServiceCommon.ContractNamespace)]
    public interface IOrderService
    {
        /// <summary>Returns every item on the menu (catalog).</summary>
        /// <returns>Array of menu items with id, name, category, price and description.</returns>
        [OperationContract]
        MenuItem[] GetMenu();

        /// <summary>Returns the toppings that can be added to burgers and sandwiches.</summary>
        /// <returns>Array of toppings with name and extra price (0.00 = free).</returns>
        [OperationContract]
        Topping[] GetToppings();

        /// <summary>Creates a new empty cart.</summary>
        /// <returns>The new cart id (8 characters), used by every other cart operation.</returns>
        [OperationContract]
        string CreateCart();

        /// <summary>Adds an item, with optional toppings, to a cart.</summary>
        /// <param name="cartId">Cart id from CreateCart.</param>
        /// <param name="itemId">Menu item id from GetMenu.</param>
        /// <param name="quantity">Quantity, 1 to 20.</param>
        /// <param name="toppings">Comma-separated topping names, e.g. "Cheese, Bacon". May be empty.</param>
        /// <returns>The updated cart, or Success = false with a reason in Message.</returns>
        [OperationContract]
        CartSummary AddToCart(string cartId, int itemId, int quantity, string toppings);

        /// <summary>Removes one line from a cart.</summary>
        /// <param name="cartId">Cart id.</param>
        /// <param name="lineId">Line id shown in the cart.</param>
        /// <returns>The updated cart, or Success = false with a reason in Message.</returns>
        [OperationContract]
        CartSummary RemoveFromCart(string cartId, int lineId);

        /// <summary>Returns the current contents and subtotal of a cart.</summary>
        /// <param name="cartId">Cart id.</param>
        /// <returns>The cart, or Success = false if it does not exist.</returns>
        [OperationContract]
        CartSummary ViewCart(string cartId);

        /// <summary>
        /// Places an order for everything in the cart. Applies 8.6% Phoenix-area sales tax and a
        /// $3.99 delivery fee (free when the subtotal is $35.00 or more). Only Phoenix metro zip
        /// codes (850xx, 852xx, 853xx) are in the delivery area. The cart is closed afterwards.
        /// </summary>
        /// <param name="cartId">Cart id.</param>
        /// <param name="customerName">Name for the order.</param>
        /// <param name="deliveryZip">5-digit delivery zip code.</param>
        /// <returns>The order receipt, or Success = false with a reason in Message.</returns>
        [OperationContract]
        OrderReceipt PlaceOrder(string cartId, string customerName, string deliveryZip);

        /// <summary>Looks up a previously placed order.</summary>
        /// <param name="orderId">Order id, e.g. "PP-1001".</param>
        /// <returns>The order receipt, or Success = false if not found.</returns>
        [OperationContract]
        OrderReceipt GetOrder(string orderId);
    }

    /// <summary>One item on the Patty Party menu.</summary>
    [DataContract(Namespace = ServiceCommon.ContractNamespace)]
    public class MenuItem
    {
        /// <summary>Unique menu id used when adding to the cart.</summary>
        [DataMember] public int ItemId { get; set; }
        /// <summary>Display name.</summary>
        [DataMember] public string Name { get; set; }
        /// <summary>Burgers, Sandwiches, Sides or Drinks.</summary>
        [DataMember] public string Category { get; set; }
        /// <summary>Base price in dollars.</summary>
        [DataMember] public decimal Price { get; set; }
        /// <summary>Short description.</summary>
        [DataMember] public string Description { get; set; }
        /// <summary>True if toppings can be added (burgers and sandwiches).</summary>
        [DataMember] public bool AllowsToppings { get; set; }
    }

    /// <summary>A topping that can be added to a burger or sandwich.</summary>
    [DataContract(Namespace = ServiceCommon.ContractNamespace)]
    public class Topping
    {
        /// <summary>Topping name, used in AddToCart.</summary>
        [DataMember] public string Name { get; set; }
        /// <summary>Extra price per item in dollars (0 = free).</summary>
        [DataMember] public decimal Price { get; set; }
    }

    /// <summary>One line in a cart or order.</summary>
    [DataContract(Namespace = ServiceCommon.ContractNamespace)]
    public class CartLine
    {
        /// <summary>Line number inside the cart, used by RemoveFromCart.</summary>
        [DataMember] public int LineId { get; set; }
        /// <summary>Menu item id.</summary>
        [DataMember] public int ItemId { get; set; }
        /// <summary>Menu item name.</summary>
        [DataMember] public string Name { get; set; }
        /// <summary>Toppings chosen, comma-separated.</summary>
        [DataMember] public string Toppings { get; set; }
        /// <summary>Quantity ordered.</summary>
        [DataMember] public int Quantity { get; set; }
        /// <summary>Item price plus topping prices, for one item.</summary>
        [DataMember] public decimal UnitPrice { get; set; }
        /// <summary>UnitPrice times Quantity.</summary>
        [DataMember] public decimal LineTotal { get; set; }
    }

    /// <summary>Result of every cart operation.</summary>
    [DataContract(Namespace = ServiceCommon.ContractNamespace)]
    public class CartSummary
    {
        /// <summary>True if the operation worked.</summary>
        [DataMember] public bool Success { get; set; }
        /// <summary>Explanation of what happened (or why it failed).</summary>
        [DataMember] public string Message { get; set; }
        /// <summary>Cart id.</summary>
        [DataMember] public string CartId { get; set; }
        /// <summary>Lines currently in the cart.</summary>
        [DataMember] public CartLine[] Lines { get; set; }
        /// <summary>Total number of items (sum of quantities).</summary>
        [DataMember] public int ItemCount { get; set; }
        /// <summary>Sum of line totals before tax and delivery.</summary>
        [DataMember] public decimal Subtotal { get; set; }
    }

    /// <summary>Receipt for a placed order.</summary>
    [DataContract(Namespace = ServiceCommon.ContractNamespace)]
    public class OrderReceipt
    {
        /// <summary>True if the order was found or placed.</summary>
        [DataMember] public bool Success { get; set; }
        /// <summary>Confirmation text or error reason.</summary>
        [DataMember] public string Message { get; set; }
        /// <summary>Order id, e.g. PP-1001.</summary>
        [DataMember] public string OrderId { get; set; }
        /// <summary>Customer name.</summary>
        [DataMember] public string CustomerName { get; set; }
        /// <summary>Delivery zip code.</summary>
        [DataMember] public string DeliveryZip { get; set; }
        /// <summary>Lines that were ordered.</summary>
        [DataMember] public CartLine[] Lines { get; set; }
        /// <summary>Sum of line totals.</summary>
        [DataMember] public decimal Subtotal { get; set; }
        /// <summary>Sales tax (8.6% of subtotal).</summary>
        [DataMember] public decimal Tax { get; set; }
        /// <summary>Delivery fee (free at $35+).</summary>
        [DataMember] public decimal DeliveryFee { get; set; }
        /// <summary>Subtotal + Tax + DeliveryFee.</summary>
        [DataMember] public decimal Total { get; set; }
        /// <summary>Time the order was placed (server local time).</summary>
        [DataMember] public string PlacedAt { get; set; }
    }
}
