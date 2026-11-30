using System;
using System.Configuration;
using System.Globalization;
using System.ServiceModel;
using System.Text;
using System.Web;
using PattyCrypto;
using PattyPartyTryIt.Components;
using PattyPartyTryIt.Proxies;

namespace PattyPartyTryIt
{
    /// <summary>
    /// Public Default page of the Patty Party application (Assignment 5, Question 1a).
    /// It introduces the application, links to the Member and Staff pages, shows the Service Directory,
    /// and has a TryIt section for every local component and remote service.
    ///
    /// Each TryIt button handler:
    ///   1. reads and checks the inputs,
    ///   2. calls the local component (DLL, cookie) or creates a proxy and calls the remote operation,
    ///   3. displays the response (or a readable error, for example if a service is not running).
    ///
    /// Integration (Question 4): the profile cookie greets returning customers, prefills the customer
    /// name and cart id used by the OrderService, and remembers the cart id returned by CreateCart.
    /// </summary>
    public partial class Default : System.Web.UI.Page
    {
        /// <summary>Base URL of the RESTful weather service, from Web.config appSettings.</summary>
        private static string WeatherBaseUrl
        {
            get { return ConfigurationManager.AppSettings["WeatherServiceBaseUrl"]; }
        }

        /// <summary>
        /// Shows the URL of each service (read from Web.config so it is always accurate) and,
        /// on the first load, applies the profile cookie to the page.
        /// </summary>
        protected void Page_Load(object sender, EventArgs e)
        {
            lblN2WUrl.Text = EndpointUrl(new Number2WordsClient());
            lblOrderUrl.Text = EndpointUrl(new OrderServiceClient());
            lblWeatherUrl.Text = HttpUtility.HtmlEncode(WeatherBaseUrl + "/Weather5day?zipcode={zipcode}");

            if (!IsPostBack)
            {
                // Only on the first request, so values the user types are not overwritten on postback.
                ApplyProfile(ProfileCookie.Load(Request), true);
            }
        }

        // ============================== PattyCrypto DLL (local component) ==============================

        /// <summary>Hashes the typed password with PasswordHasher.HashPassword and shows the stored value.</summary>
        protected void btnHash_Click(object sender, EventArgs e)
        {
            try
            {
                string stored = PasswordHasher.HashPassword(txtHashInput.Text);
                txtStoredHash.Text = stored; // copied into the box so Verify can use it
                lblHashResult.Text = "Stored value (salt:hash):<br />" + HttpUtility.HtmlEncode(stored) +
                                     "<br />Click Hash again: the salt changes, so the stored value changes too.";
            }
            catch (ArgumentException ex)
            {
                lblHashResult.Text = "Error: " + HttpUtility.HtmlEncode(ex.Message);
            }
        }

        /// <summary>Checks the second password against the stored value with PasswordHasher.VerifyPassword.</summary>
        protected void btnVerify_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtStoredHash.Text))
            {
                lblHashResult.Text = "Click Hash first to create a stored value.";
                return;
            }

            bool match = PasswordHasher.VerifyPassword(txtVerifyInput.Text, txtStoredHash.Text.Trim());
            lblHashResult.Text = match
                ? "Match: the password is correct (login would succeed)."
                : "No match: wrong password or invalid stored value (login would fail).";
        }

        // ============================== Profile cookie (local component) ==============================

        /// <summary>Saves the name and favorite item into the profile cookie, keeping the saved cart id.</summary>
        protected void btnCookieSave_Click(object sender, EventArgs e)
        {
            UserProfile existing = ProfileCookie.Load(Request);
            var profile = new UserProfile
            {
                Name = txtCookieName.Text,
                FavoriteItem = txtCookieFav.Text,
                CartId = existing != null ? existing.CartId : txtCartId.Text
            };

            UserProfile saved = ProfileCookie.Save(Response, profile);
            lblCookieResult.Text = "Cookie saved for 30 days.<br />" + DescribeProfile(saved);
            ApplyProfile(saved, false);
        }

        /// <summary>Reads the profile cookie the browser sent with this request.</summary>
        protected void btnCookieLoad_Click(object sender, EventArgs e)
        {
            UserProfile profile = ProfileCookie.Load(Request);
            lblCookieResult.Text = profile == null
                ? "No profile cookie found in this browser."
                : "Cookie loaded.<br />" + DescribeProfile(profile);
        }

        /// <summary>Deletes the profile cookie and hides the greeting.</summary>
        protected void btnCookieClear_Click(object sender, EventArgs e)
        {
            ProfileCookie.Clear(Response);
            lblWelcome.Visible = false;
            lblCookieResult.Text = "Cookie cleared. Reload the page: the greeting is gone and Load finds no cookie.";
        }

        /// <summary>
        /// Fills the page from a saved profile: greeting, cookie boxes and, on first load,
        /// the OrderService Cart id and Customer name boxes.
        /// </summary>
        /// <param name="profile">Profile from the cookie, or null for a first-time visitor.</param>
        /// <param name="prefillOrderForm">True on first load, to prefill the cart id and customer name.</param>
        private void ApplyProfile(UserProfile profile, bool prefillOrderForm)
        {
            if (profile == null)
            {
                lblWelcome.Visible = false;
                return;
            }

            // Greeting for returning customers.
            string name = string.IsNullOrEmpty(profile.Name) ? "back" : "back, " + HttpUtility.HtmlEncode(profile.Name);
            string fav = string.IsNullOrEmpty(profile.FavoriteItem)
                ? ""
                : " Craving your favorite, the " + HttpUtility.HtmlEncode(profile.FavoriteItem) + "?";
            lblWelcome.Text = "Welcome " + name + "!" + fav;
            lblWelcome.Visible = true;

            txtCookieName.Text = profile.Name;
            txtCookieFav.Text = profile.FavoriteItem;

            if (prefillOrderForm)
            {
                if (!string.IsNullOrEmpty(profile.CartId)) txtCartId.Text = profile.CartId;
                if (!string.IsNullOrEmpty(profile.Name)) txtCustomer.Text = profile.Name;
            }
        }

        /// <summary>Formats a profile for display in a result label (HTML-encoded).</summary>
        private static string DescribeProfile(UserProfile p)
        {
            return "Name: " + HttpUtility.HtmlEncode(p.Name) +
                   "<br />Favorite item: " + HttpUtility.HtmlEncode(p.FavoriteItem) +
                   "<br />Cart id: " + HttpUtility.HtmlEncode(string.IsNullOrEmpty(p.CartId) ? "(none)" : p.CartId) +
                   "<br />Last saved: " + HttpUtility.HtmlEncode(p.LastSaved);
        }

        // ============================== Number2Words (SOAP) ==============================

        /// <summary>Invokes Number2Words with the number typed by the user.</summary>
        protected void btnNumber2Words_Click(object sender, EventArgs e)
        {
            var client = new Number2WordsClient();
            try
            {
                string result = client.Number2Words(txtNumber.Text);
                lblN2WResult.Text = HttpUtility.HtmlEncode(result);
                client.Close();
            }
            catch (Exception ex)
            {
                client.Abort();
                lblN2WResult.Text = ServiceError("Number2Words", ex);
            }
        }

        // ============================== Weather5day (REST) ==============================

        /// <summary>Sends an HTTP GET to the Weather5day REST endpoint and lists the returned days.</summary>
        protected void btnWeather_Click(object sender, EventArgs e)
        {
            string url = WeatherRestClient.BuildUrl(WeatherBaseUrl, txtZip.Text.Trim());
            lblWeatherCall.Text = "GET " + HttpUtility.HtmlEncode(url);
            try
            {
                string[] days = WeatherRestClient.GetForecast(url);
                var sb = new StringBuilder();
                foreach (string day in days)
                {
                    sb.Append(HttpUtility.HtmlEncode(day)).Append("<br />");
                }
                lblWeatherResult.Text = days.Length == 0 ? "No forecast returned." : sb.ToString();
            }
            catch (Exception ex)
            {
                lblWeatherResult.Text = ServiceError("Weather5day", ex);
            }
        }

        // ============================== OrderService (SOAP) ==============================

        /// <summary>Invokes GetMenu and shows the items in a table.</summary>
        protected void btnGetMenu_Click(object sender, EventArgs e)
        {
            var client = new OrderServiceClient();
            try
            {
                MenuItem[] menu = client.GetMenu();
                client.Close();
                lblMenuResult.Text = menu.Length + " menu items returned.";
                gvMenu.DataSource = menu;
                gvMenu.DataBind();
            }
            catch (Exception ex)
            {
                client.Abort();
                lblMenuResult.Text = ServiceError("GetMenu", ex);
            }
        }

        /// <summary>Invokes GetToppings and shows them in a table.</summary>
        protected void btnGetToppings_Click(object sender, EventArgs e)
        {
            var client = new OrderServiceClient();
            try
            {
                Topping[] toppings = client.GetToppings();
                client.Close();
                lblToppingsResult.Text = toppings.Length + " toppings returned.";
                gvToppings.DataSource = toppings;
                gvToppings.DataBind();
            }
            catch (Exception ex)
            {
                client.Abort();
                lblToppingsResult.Text = ServiceError("GetToppings", ex);
            }
        }

        /// <summary>Invokes CreateCart, copies the new id into the Cart id box, and saves it in the profile cookie.</summary>
        protected void btnCreateCart_Click(object sender, EventArgs e)
        {
            var client = new OrderServiceClient();
            try
            {
                string cartId = client.CreateCart();
                client.Close();
                txtCartId.Text = cartId;

                // Integration: remember the cart in the profile cookie so it survives closing the browser.
                ProfileCookie.SaveCartId(Request, Response, cartId);
                lblCreateCartResult.Text = "New cart id: " + HttpUtility.HtmlEncode(cartId) + " (saved in the profile cookie)";
            }
            catch (Exception ex)
            {
                client.Abort();
                lblCreateCartResult.Text = ServiceError("CreateCart", ex);
            }
        }

        /// <summary>Checks the numeric inputs, then invokes AddToCart.</summary>
        protected void btnAddToCart_Click(object sender, EventArgs e)
        {
            int itemId, quantity;
            if (!int.TryParse(txtItemId.Text.Trim(), out itemId) || !int.TryParse(txtQuantity.Text.Trim(), out quantity))
            {
                lblCartResult.Text = "Item id and quantity must be whole numbers.";
                ClearGrid(gvCart);
                return;
            }

            var client = new OrderServiceClient();
            try
            {
                CartSummary cart = client.AddToCart(txtCartId.Text.Trim(), itemId, quantity, txtToppings.Text);
                client.Close();
                ShowCart(cart);
            }
            catch (Exception ex)
            {
                client.Abort();
                lblCartResult.Text = ServiceError("AddToCart", ex);
            }
        }

        /// <summary>Invokes ViewCart for the cart id in the box.</summary>
        protected void btnViewCart_Click(object sender, EventArgs e)
        {
            var client = new OrderServiceClient();
            try
            {
                CartSummary cart = client.ViewCart(txtCartId.Text.Trim());
                client.Close();
                ShowCart(cart);
            }
            catch (Exception ex)
            {
                client.Abort();
                lblCartResult.Text = ServiceError("ViewCart", ex);
            }
        }

        /// <summary>Checks the line id, then invokes RemoveFromCart.</summary>
        protected void btnRemoveFromCart_Click(object sender, EventArgs e)
        {
            int lineId;
            if (!int.TryParse(txtLineId.Text.Trim(), out lineId))
            {
                lblCartResult.Text = "Line id must be a whole number (see the Line column of the cart).";
                ClearGrid(gvCart);
                return;
            }

            var client = new OrderServiceClient();
            try
            {
                CartSummary cart = client.RemoveFromCart(txtCartId.Text.Trim(), lineId);
                client.Close();
                ShowCart(cart);
            }
            catch (Exception ex)
            {
                client.Abort();
                lblCartResult.Text = ServiceError("RemoveFromCart", ex);
            }
        }

        /// <summary>Invokes PlaceOrder for the current cart and copies the new order id into the Order id box.</summary>
        protected void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            var client = new OrderServiceClient();
            try
            {
                OrderReceipt receipt = client.PlaceOrder(txtCartId.Text.Trim(), txtCustomer.Text, txtDeliveryZip.Text);
                client.Close();
                if (receipt.Success)
                {
                    txtOrderId.Text = receipt.OrderId;
                }
                ShowReceipt(receipt);
            }
            catch (Exception ex)
            {
                client.Abort();
                lblOrderResult.Text = ServiceError("PlaceOrder", ex);
            }
        }

        /// <summary>Invokes GetOrder for the order id in the box.</summary>
        protected void btnGetOrder_Click(object sender, EventArgs e)
        {
            var client = new OrderServiceClient();
            try
            {
                OrderReceipt receipt = client.GetOrder(txtOrderId.Text.Trim());
                client.Close();
                ShowReceipt(receipt);
            }
            catch (Exception ex)
            {
                client.Abort();
                lblOrderResult.Text = ServiceError("GetOrder", ex);
            }
        }

        // ============================== Display helpers ==============================

        /// <summary>Shows a CartSummary: message, item count, subtotal, and the lines in a table.</summary>
        private void ShowCart(CartSummary cart)
        {
            if (!cart.Success)
            {
                lblCartResult.Text = "Failed: " + HttpUtility.HtmlEncode(cart.Message);
                ClearGrid(gvCart);
                return;
            }

            lblCartResult.Text = HttpUtility.HtmlEncode(cart.Message) + "<br />Cart " + HttpUtility.HtmlEncode(cart.CartId) +
                                 ": " + cart.ItemCount + " item(s), subtotal " + Money(cart.Subtotal);
            gvCart.DataSource = cart.Lines;
            gvCart.DataBind();
        }

        /// <summary>Shows an OrderReceipt: message, totals, and the ordered lines in a table.</summary>
        private void ShowReceipt(OrderReceipt receipt)
        {
            if (!receipt.Success)
            {
                lblOrderResult.Text = "Failed: " + HttpUtility.HtmlEncode(receipt.Message);
                ClearGrid(gvOrderLines);
                return;
            }

            lblOrderResult.Text =
                HttpUtility.HtmlEncode(receipt.Message) + "<br />" +
                "Order " + HttpUtility.HtmlEncode(receipt.OrderId) + " for " + HttpUtility.HtmlEncode(receipt.CustomerName) +
                ", delivery zip " + HttpUtility.HtmlEncode(receipt.DeliveryZip) + ", placed " + HttpUtility.HtmlEncode(receipt.PlacedAt) + "<br />" +
                "Subtotal " + Money(receipt.Subtotal) + " + Tax " + Money(receipt.Tax) +
                " + Delivery " + Money(receipt.DeliveryFee) + " = <b>Total " + Money(receipt.Total) + "</b>";
            gvOrderLines.DataSource = receipt.Lines;
            gvOrderLines.DataBind();
        }

        /// <summary>Empties a result table.</summary>
        private static void ClearGrid(System.Web.UI.WebControls.GridView grid)
        {
            grid.DataSource = null;
            grid.DataBind();
        }

        // ============================== Session state component (Ruchita Basavaraj Alur) ==============================

        /// <summary>Saves the menu item from the text box as the last viewed item in this user's Session.</summary>
        protected void btnRuchitaSessionSave_Click(object sender, EventArgs e)
        {
            try
            {
                string itemName = txtSessionItem.Text.Trim();
                SessionStateComponent.SaveLastViewedItem(Session, itemName);
                lblRuchitaSessionResult.Text = "Saved menu item: " + HttpUtility.HtmlEncode(itemName);
            }
            catch (ArgumentException ex)
            {
                lblRuchitaSessionResult.Text = "Error: " + HttpUtility.HtmlEncode(ex.Message);
            }
        }

        /// <summary>Reads the last viewed menu item back from this user's Session.</summary>
        protected void btnRuchitaSessionRetrieve_Click(object sender, EventArgs e)
        {
            string itemName = SessionStateComponent.GetLastViewedItem(Session);
            lblRuchitaSessionResult.Text = string.IsNullOrEmpty(itemName)
                ? "No menu item has been saved in this session."
                : "Retrieved menu item: " + HttpUtility.HtmlEncode(itemName);
        }

        /// <summary>Removes the last viewed menu item from this user's Session.</summary>
        protected void btnRuchitaSessionClear_Click(object sender, EventArgs e)
        {
            SessionStateComponent.ClearLastViewedItem(Session);
            lblRuchitaSessionResult.Text = "Session item cleared.";
        }

        // ============================== Global.asax component (Ruchita Basavaraj Alur) ==============================

        /// <summary>
        /// Reads the values that Global.asax stored in Application state: the start time written by
        /// Application_Start and the session counter updated by Session_Start.
        /// </summary>
        protected void btnGlobalShow_Click(object sender, EventArgs e)
        {
            // Touching Session makes sure this browser has a session, so Session_Start has run for it.
            Session["GlobalTryItVisited"] = true;

            object started = Application["ApplicationStartTime"];
            object total = Application["TotalSessions"];

            string startText = started is DateTime
                ? ((DateTime)started).ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)
                : "(not recorded yet)";

            lblGlobalResult.Text =
                "Application_Start ran at: " + HttpUtility.HtmlEncode(startText) + "<br />" +
                "Sessions started since then (Session_Start count): " + HttpUtility.HtmlEncode(Convert.ToString(total ?? 0)) + "<br />" +
                "Your session id: " + HttpUtility.HtmlEncode(Session.SessionID);
        }

        /// <summary>
        /// Ends the current session with Session.Abandon. The next request from this browser gets a new
        /// session, so Session_Start in Global.asax runs again and the counter goes up by one.
        /// </summary>
        protected void btnGlobalNewSession_Click(object sender, EventArgs e)
        {
            Session.Abandon();
            // Clear the session cookie so the browser really starts a new session on the next request.
            Response.Cookies.Add(new HttpCookie("ASP.NET_SessionId", ""));
            lblGlobalResult.Text = "Session ended. Select Show Application state to start a new session and see the count go up.";
        }

        // ============================== DeliveryFeeCalculator service (Ruchita Basavaraj Alur) ==============================

        /// <summary>
        /// Calls the DeliveryFeeCalculator WCF service with the subtotal and distance from the text boxes
        /// and shows whether delivery is available and what it costs.
        /// </summary>
        protected void btnCalculateDeliveryFee_Click(object sender, EventArgs e)
        {
            decimal subtotal;
            decimal distance;
            if (!decimal.TryParse(txtDeliverySubtotal.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out subtotal) ||
                !decimal.TryParse(txtDeliveryDistance.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out distance))
            {
                lblDeliveryFeeResult.Text = "Please enter valid numbers for the subtotal and the distance.";
                return;
            }

            var client = new DeliveryFeeCalculatorClient();
            try
            {
                DeliveryFeeResult result = client.CalculateDeliveryFee(subtotal, distance);
                client.Close();
                lblDeliveryFeeResult.Text = result.IsAvailable
                    ? HttpUtility.HtmlEncode(result.Message) + " Delivery fee: " + Money(result.Fee)
                    : HttpUtility.HtmlEncode(result.Message);
            }
            catch (Exception ex)
            {
                client.Abort();
                lblDeliveryFeeResult.Text = ServiceError("CalculateDeliveryFee", ex);
            }
        }

        /// <summary>Formats a dollar amount, e.g. $12.50.</summary>
        private static string Money(decimal value)
        {
            return value.ToString("C", CultureInfo.GetCultureInfo("en-US"));
        }

        /// <summary>Returns the endpoint address of a WCF proxy without opening a connection.</summary>
        private static string EndpointUrl(ICommunicationObject client)
        {
            string url = "";
            var n2w = client as Number2WordsClient;
            var order = client as OrderServiceClient;
            if (n2w != null) url = n2w.Endpoint.Address.Uri.ToString();
            if (order != null) url = order.Endpoint.Address.Uri.ToString();
            client.Abort(); // the proxy was never opened; Abort just releases it
            return HttpUtility.HtmlEncode(url) + " (WSDL: " + HttpUtility.HtmlEncode(url) + "?wsdl)";
        }

        /// <summary>Builds a readable error message when a service call fails.</summary>
        private static string ServiceError(string operation, Exception ex)
        {
            string hint = ex is EndpointNotFoundException || ex is System.Net.WebException
                ? " Make sure the PattyPartyServices project is running."
                : "";
            return "Error calling " + operation + ": " + HttpUtility.HtmlEncode(ex.Message) + hint;
        }

        // ============================== WebDownload service (Aarav Neogy) ==============================

        /// <summary>Longest part of the downloaded page shown on screen, so a large page does not flood the TryIt.</summary>
        private const int WebDownloadPreviewLength = 2000;

        /// <summary>
        /// Calls Aarav's WebDownload SOAP service (website75 Page2) with the typed URL and shows the start of
        /// the returned page content, HTML-encoded so it is displayed as text instead of being rendered.
        /// </summary>
        protected void btnWebDownload_Click(object sender, EventArgs e)
        {
            string url = txtWebDownloadUrl.Text.Trim();
            Uri parsed;
            if (!Uri.TryCreate(url, UriKind.Absolute, out parsed) ||
                (parsed.Scheme != Uri.UriSchemeHttp && parsed.Scheme != Uri.UriSchemeHttps))
            {
                lblWebDownloadResult.Text = "Please enter a full http:// or https:// URL, for example https://example.com";
                return;
            }

            var client = new WebDownloadClient();
            try
            {
                string content = client.WebDownload(url) ?? "";
                client.Close();

                if (content.Length == 0)
                {
                    lblWebDownloadResult.Text = "The service returned no content for " + HttpUtility.HtmlEncode(url) + ".";
                    return;
                }

                string preview = content.Length > WebDownloadPreviewLength
                    ? content.Substring(0, WebDownloadPreviewLength) + "\n..."
                    : content;
                lblWebDownloadResult.Text =
                    "Downloaded " + content.Length.ToString("N0", CultureInfo.InvariantCulture) + " characters from " +
                    HttpUtility.HtmlEncode(url) + ". First part of the content:<br /><br />" + HttpUtility.HtmlEncode(preview);
            }
            catch (Exception ex)
            {
                client.Abort();
                lblWebDownloadResult.Text = ServiceError("WebDownload", ex);
            }
        }

        // ============================== Session State component ==============================

        protected void btnSessionSave_Click(object sender, EventArgs e)
        {
            string preference = txtSessionPreference.Text.Trim();

            if (string.IsNullOrWhiteSpace(preference))
            {
                lblSessionResult.Text = "Please enter a delivery preference first.";
                return;
            }

            SessionStateComponent.SaveLastViewedItem(Session, preference);
            lblSessionResult.Text = "Saved in Session: " + HttpUtility.HtmlEncode(preference);
        }

        protected void btnSessionLoad_Click(object sender, EventArgs e)
        {
            string preference = SessionStateComponent.GetLastViewedItem(Session);

            lblSessionResult.Text = string.IsNullOrEmpty(preference)
                ? "No session value found. Save a preference first."
                : "Loaded from Session: " + HttpUtility.HtmlEncode(preference);
        }

        protected void btnSessionClear_Click(object sender, EventArgs e)
        {
            SessionStateComponent.ClearLastViewedItem(Session);
            txtSessionPreference.Text = "";
            lblSessionResult.Text = "Session value cleared.";
        }

    }
}
