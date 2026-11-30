using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Web.Script.Serialization;

// ============================================================================================
// Service proxies used by the TryIt page.
//
// SOAP services (Number2Words, OrderService):
//   These are WCF client proxies built on ClientBase<T>. This is the same kind of class that
//   Visual Studio's "Add Service Reference" generates from the WSDL; it is written out here so
//   the solution builds on any computer without regenerating references. The contract
//   namespace and data contract names match the WSDL published by PattyPartyServices exactly.
//   Endpoint addresses and bindings are read from this project's Web.config
//   (<system.serviceModel><client>), so changing the port only requires editing Web.config.
//
// RESTful service (Weather5day):
//   Called with a plain HTTP GET and the JSON response is deserialized, which is how any
//   REST client (browser, JavaScript, mobile app) would consume it.
// ============================================================================================
namespace PattyPartyTryIt.Proxies
{
    /// <summary>XML namespace used by the Patty Party services (must match the service side).</summary>
    internal static class Ns
    {
        public const string Value = "http://pattyparty.local/services";
    }

    // ------------------------------- Number2Words (SOAP) -------------------------------

    /// <summary>Client-side copy of the Number2Words service contract.</summary>
    [ServiceContract(Namespace = Ns.Value, Name = "INumber2Words")]
    public interface INumber2Words
    {
        /// <summary>Converts a digit string into an easy-to-remember vanity string.</summary>
        [OperationContract]
        string Number2Words(string number);
    }

    /// <summary>WCF proxy for Number2Words.svc (endpoint "Number2WordsEndpoint" in Web.config).</summary>
    public class Number2WordsClient : ClientBase<INumber2Words>, INumber2Words
    {
        /// <summary>Creates the proxy using the named endpoint in Web.config.</summary>
        public Number2WordsClient() : base("Number2WordsEndpoint") { }

        /// <summary>Calls the remote Number2Words operation.</summary>
        public string Number2Words(string number)
        {
            return Channel.Number2Words(number);
        }
    }

    // ------------------------------- OrderService (SOAP) -------------------------------

    /// <summary>Client-side copy of the Order service contract.</summary>
    [ServiceContract(Namespace = Ns.Value, Name = "IOrderService")]
    public interface IOrderService
    {
        [OperationContract] MenuItem[] GetMenu();
        [OperationContract] Topping[] GetToppings();
        [OperationContract] string CreateCart();
        [OperationContract] CartSummary AddToCart(string cartId, int itemId, int quantity, string toppings);
        [OperationContract] CartSummary RemoveFromCart(string cartId, int lineId);
        [OperationContract] CartSummary ViewCart(string cartId);
        [OperationContract] OrderReceipt PlaceOrder(string cartId, string customerName, string deliveryZip);
        [OperationContract] OrderReceipt GetOrder(string orderId);
    }

    /// <summary>WCF proxy for OrderService.svc (endpoint "OrderServiceEndpoint" in Web.config).</summary>
    public class OrderServiceClient : ClientBase<IOrderService>, IOrderService
    {
        /// <summary>Creates the proxy using the named endpoint in Web.config.</summary>
        public OrderServiceClient() : base("OrderServiceEndpoint") { }

        public MenuItem[] GetMenu() { return Channel.GetMenu(); }
        public Topping[] GetToppings() { return Channel.GetToppings(); }
        public string CreateCart() { return Channel.CreateCart(); }
        public CartSummary AddToCart(string cartId, int itemId, int quantity, string toppings) { return Channel.AddToCart(cartId, itemId, quantity, toppings); }
        public CartSummary RemoveFromCart(string cartId, int lineId) { return Channel.RemoveFromCart(cartId, lineId); }
        public CartSummary ViewCart(string cartId) { return Channel.ViewCart(cartId); }
        public OrderReceipt PlaceOrder(string cartId, string customerName, string deliveryZip) { return Channel.PlaceOrder(cartId, customerName, deliveryZip); }
        public OrderReceipt GetOrder(string orderId) { return Channel.GetOrder(orderId); }
    }

    // Data contracts: same names, members and namespace as the service side.

    /// <summary>Menu item returned by GetMenu.</summary>
    [DataContract(Namespace = Ns.Value)]
    public class MenuItem
    {
        [DataMember] public int ItemId { get; set; }
        [DataMember] public string Name { get; set; }
        [DataMember] public string Category { get; set; }
        [DataMember] public decimal Price { get; set; }
        [DataMember] public string Description { get; set; }
        [DataMember] public bool AllowsToppings { get; set; }
    }

    /// <summary>Topping returned by GetToppings.</summary>
    [DataContract(Namespace = Ns.Value)]
    public class Topping
    {
        [DataMember] public string Name { get; set; }
        [DataMember] public decimal Price { get; set; }
    }

    /// <summary>One line in a cart or order.</summary>
    [DataContract(Namespace = Ns.Value)]
    public class CartLine
    {
        [DataMember] public int LineId { get; set; }
        [DataMember] public int ItemId { get; set; }
        [DataMember] public string Name { get; set; }
        [DataMember] public string Toppings { get; set; }
        [DataMember] public int Quantity { get; set; }
        [DataMember] public decimal UnitPrice { get; set; }
        [DataMember] public decimal LineTotal { get; set; }
    }

    /// <summary>Result of a cart operation.</summary>
    [DataContract(Namespace = Ns.Value)]
    public class CartSummary
    {
        [DataMember] public bool Success { get; set; }
        [DataMember] public string Message { get; set; }
        [DataMember] public string CartId { get; set; }
        [DataMember] public CartLine[] Lines { get; set; }
        [DataMember] public int ItemCount { get; set; }
        [DataMember] public decimal Subtotal { get; set; }
    }

    /// <summary>Receipt for a placed order.</summary>
    [DataContract(Namespace = Ns.Value)]
    public class OrderReceipt
    {
        [DataMember] public bool Success { get; set; }
        [DataMember] public string Message { get; set; }
        [DataMember] public string OrderId { get; set; }
        [DataMember] public string CustomerName { get; set; }
        [DataMember] public string DeliveryZip { get; set; }
        [DataMember] public CartLine[] Lines { get; set; }
        [DataMember] public decimal Subtotal { get; set; }
        [DataMember] public decimal Tax { get; set; }
        [DataMember] public decimal DeliveryFee { get; set; }
        [DataMember] public decimal Total { get; set; }
        [DataMember] public string PlacedAt { get; set; }
    }

    // ------------------------------- Weather5day (REST) -------------------------------

    /// <summary>Minimal REST client for the Weather5day service.</summary>
    public static class WeatherRestClient
    {
        /// <summary>Builds the full REST URL that will be called for a zip code.</summary>
        /// <param name="baseUrl">Service base URL, e.g. http://localhost:50501/WeatherService.svc</param>
        /// <param name="zipcode">Zip code entered by the user.</param>
        public static string BuildUrl(string baseUrl, string zipcode)
        {
            return baseUrl.TrimEnd('/') + "/Weather5day?zipcode=" + WebUtility.UrlEncode(zipcode ?? "");
        }

        /// <summary>
        /// Sends HTTP GET to the Weather5day REST endpoint and converts the JSON array to string[].
        /// </summary>
        /// <param name="url">Full URL from BuildUrl.</param>
        /// <returns>The forecast lines returned by the service.</returns>
        public static string[] GetForecast(string url)
        {
            var request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "GET";
            request.Accept = "application/json";
            request.Timeout = 60000; // the service itself calls two external APIs

            using (var response = (HttpWebResponse)request.GetResponse())
            using (var reader = new StreamReader(response.GetResponseStream()))
            {
                string json = reader.ReadToEnd();
                List<string> lines = new JavaScriptSerializer().Deserialize<List<string>>(json);
                return lines == null ? new string[0] : lines.ToArray();
            }
        }
    }

    // ------------------------------- WebDownload (SOAP, Aarav Neogy) -------------------------------

    /// <summary>
    /// Client-side copy of Aarav's Assignment 3 WebDownload service contract. It matches the WSDL at
    /// website75/Page2/Service1.svc?singleWsdl: portType IService1 in namespace http://tempuri.org/,
    /// one operation WebDownload(string url) returning string.
    /// </summary>
    [ServiceContract(Namespace = "http://tempuri.org/", Name = "IService1")]
    public interface IService1
    {
        /// <summary>Downloads the page at the given URL and returns its content.</summary>
        [OperationContract]
        string WebDownload(string url);
    }

    /// <summary>WCF proxy for the WebDownload service. Uses the "WebDownloadEndpoint" entry in Web.config.</summary>
    public class WebDownloadClient : ClientBase<IService1>, IService1
    {
        /// <summary>Creates the proxy using the named endpoint in Web.config.</summary>
        public WebDownloadClient() : base("WebDownloadEndpoint") { }

        /// <summary>Calls the remote WebDownload operation.</summary>
        public string WebDownload(string url)
        {
            return Channel.WebDownload(url);
        }
    }
}
