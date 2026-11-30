<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="PattyPartyTryIt.Default" MaintainScrollPositionOnPostback="true" %>
<%@ Register Src="~/Components/Captcha.ascx" TagPrefix="uc" TagName="Captcha" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Patty Party: Online Burger Ordering</title>
    <style>
        body { font-family: "Segoe UI", Arial, sans-serif; background: #fff8ef; color: #2b2118; margin: 0; }
        .banner { background: #d9480f; color: #fff; padding: 18px 28px; }
        .banner h1 { margin: 0; font-size: 28px; }
        .banner p { margin: 4px 0 0 0; }
        .wrap { max-width: 1000px; margin: 0 auto; padding: 16px 20px 40px 20px; }
        .service { background: #fff; border: 1px solid #f0d9c4; border-radius: 8px; padding: 16px 20px; margin: 18px 0; }
        .service h2 { margin-top: 0; color: #b33c0c; }
        .op { border-top: 1px dashed #f0d9c4; padding-top: 12px; margin-top: 12px; }
        .op h3 { margin: 0 0 6px 0; font-size: 16px; }
        .meta { font-size: 13px; color: #6b5a4b; margin: 2px 0; }
        .sig { font-family: Consolas, monospace; background: #fdf1e5; padding: 2px 6px; border-radius: 4px; }
        .row { margin: 8px 0; }
        .row label { display: inline-block; min-width: 130px; }
        input[type=text] { padding: 4px 6px; width: 220px; }
        .btn { background: #d9480f; color: #fff; border: 0; padding: 6px 14px; border-radius: 4px; cursor: pointer; }
        .btn:hover { background: #b33c0c; }
        .out { display: block; margin-top: 8px; padding: 8px 10px; background: #f6f6f6; border-left: 4px solid #d9480f; white-space: pre-wrap; }
        .grid { border-collapse: collapse; margin-top: 8px; font-size: 14px; }
        .grid th, .grid td { border: 1px solid #e3cdb8; padding: 4px 8px; text-align: left; }
        .grid th { background: #fbe3cf; }
        .hint { font-size: 12px; color: #8a7562; }
        .nav a.btn { display: inline-block; text-decoration: none; margin-right: 8px; }
        .dir { border-collapse: collapse; width: 100%; font-size: 13px; }
        .dir th, .dir td { border: 1px solid #e3cdb8; padding: 4px 6px; text-align: left; vertical-align: top; }
        .dir th { background: #fbe3cf; }
        .dir tr.member td { background: #fdf1e5; font-weight: bold; }
        .welcome { background: #fff3bf; border: 1px solid #f0d9a0; padding: 8px 12px; border-radius: 6px; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="banner">
            <h1>Patty Party</h1>
            <p>Online burger ordering: browse the menu, build a cart, and get it delivered anywhere in the Phoenix metro area.</p>
        </div>
        <div class="wrap">
            <!-- Greeting from the profile cookie (Dennis: cookie component). Hidden for first-time visitors. -->
            <asp:Label ID="lblWelcome" runat="server" CssClass="welcome" Visible="false" />

            <!-- ===================== About the application (public Default page, A5 Q1a) ===================== -->
            <div class="service">
                <h2>About Patty Party</h2>
                <p>Patty Party is a service-oriented web application for a fictional burger restaurant. Customers can browse the
                   menu and toppings, add items to a cart, check the 5-day delivery weather, and place delivery orders. The
                   restaurant hotline number is shown as an easy-to-remember vanity number (1-800-PATTY-PARTY).</p>
                <p><b>Member accounts:</b> new customers can sign up with a username, password and image verifier (CAPTCHA).
                   Passwords are hashed locally with the PattyCrypto DLL before being saved to Member.xml. Member signup,
                   member login and the protected Member page are implemented.</p>
                <p><b>Staff accounts:</b> staff sign in using administrator-managed accounts stored in Staff.xml. Staff login
                   and the protected Staff page are implemented.</p>
                <p><b>How to test (TA / grader):</b> every component and service is listed in the Service Directory below, and each
                   row links to a TryIt section on this page with sample inputs already filled in. Test cases are listed in each section.</p>
                <div class="nav">
                    <a class="btn" href="Member/Signup.aspx">Member Signup</a>
                    <a class="btn" href="Member/Login.aspx">Member Login</a>
                    <a class="btn" href="Member/MemberPage.aspx">Member Page</a>
                    <a class="btn" href="Staff/StaffLogin.aspx">Staff Login</a>
                    <a class="btn" href="Staff/StaffPage.aspx">Staff Page</a>
                </div>
            </div>

            <!-- ===================== Application and Components Summary Table (Service Directory) ===================== -->
            <div class="service" id="directory">
                <h2>Service Directory (Application and Components Summary Table)</h2>
                <table class="dir">
                    <tr><td colspan="7"><b>Team Group75.</b> Percentage of overall contribution:
                        Dennis Gibson 33.3%, Aarav Neogy 33.3%, Ruchita Basavaraj Alur 33.3%</td></tr>
                    <tr><td colspan="7"><b>Deployment URL:</b>
                        <a href="<%= Request.Url.AbsoluteUri %>"><%= HttpUtility.HtmlEncode(Request.Url.AbsoluteUri) %></a></td></tr>
                    <tr>
                        <th>Provider</th><th>Component type</th><th>Operation</th><th>Parameters (type)</th>
                        <th>Return type</th><th>Description</th><th>TryIt</th>
                    </tr>

                    <!-- ===== Dennis Gibson ===== -->
                    <tr class="member"><td colspan="7">Dennis Gibson</td></tr>
                    <tr><td>Dennis Gibson</td><td>ASPX page and server controls</td><td>Default.aspx</td><td>none</td><td>page</td>
                        <td>Public Default page: introduces the application, links to Member and Staff pages, hosts the directory and TryIt sections.</td>
                        <td><a href="#directory">This page</a></td></tr>
                    <tr><td>Dennis Gibson</td><td>DLL class library (PattyCrypto)</td><td>PasswordHasher.HashPassword</td><td>password (string)</td><td>string ("salt:hash")</td>
                        <td>Salted SHA-256 hash, computed locally so passwords never travel in clear text. Used when saving accounts to Member.xml / Staff.xml.</td>
                        <td><a href="#tryit-hash">TryIt</a></td></tr>
                    <tr><td>Dennis Gibson</td><td>DLL class library (PattyCrypto)</td><td>PasswordHasher.VerifyPassword</td><td>password (string), storedValue (string)</td><td>bool</td>
                        <td>Re-hashes a typed password with the stored salt and compares. Used at login.</td>
                        <td><a href="#tryit-hash">TryIt</a></td></tr>
                    <tr><td>Dennis Gibson</td><td>ASP.NET Web Forms authentication</td><td>Member signup and login</td><td>username, password, CAPTCHA</td><td>authenticated member session</td>
                        <td>Creates member accounts in Member.xml, verifies hashed passwords, and protects the Member page.</td>
                        <td><a href="Member/Signup.aspx">Signup</a> / <a href="Member/Login.aspx">Login</a></td></tr>
                    <tr><td>Dennis Gibson</td><td>ASP.NET Web Forms authentication</td><td>Staff login and authorization</td><td>username, password</td><td>authenticated staff session</td>
                        <td>Verifies administrator-managed Staff.xml credentials and protects the Staff page with staff authorization.</td>
                        <td><a href="Staff/StaffLogin.aspx">Login</a> / <a href="Staff/StaffPage.aspx">Staff page</a></td></tr>
                    <tr><td>Dennis Gibson</td><td>Cookie (state management)</td><td>ProfileCookie.Save / Load / Clear</td><td>UserProfile (Name, FavoriteItem, CartId: string)</td><td>UserProfile</td>
                        <td>Persistent 30-day cookie that remembers the customer's name, favorite item and open cart id. Drives the greeting and prefills the order form.</td>
                        <td><a href="#tryit-cookie">TryIt</a></td></tr>
                    <tr><td>Dennis Gibson</td><td>WSDL service (SOAP)</td><td>Number2Words</td><td>number (string)</td><td>string</td>
                        <td>Converts a phone number into an easy-to-remember vanity string, e.g. 18007288972789 to 1-800-PATTY-PARTY.</td>
                        <td><a href="#tryit-n2w">TryIt</a></td></tr>
                    <tr><td>Dennis Gibson</td><td>RESTful service (JSON)</td><td>Weather5day</td><td>zipcode (string)</td><td>string[]</td>
                        <td>5-day forecast with a delivery outlook for a U.S. zip code (Zippopotam.us + api.weather.gov).</td>
                        <td><a href="#tryit-weather">TryIt</a></td></tr>
                    <tr><td>Dennis Gibson</td><td>WSDL service (SOAP, stateful)</td><td>OrderService: GetMenu, GetToppings</td><td>none</td><td>MenuItem[], Topping[]</td>
                        <td>Menu catalog and toppings, read from menu.xml.</td>
                        <td><a href="#tryit-order">TryIt</a></td></tr>
                    <tr><td>Dennis Gibson</td><td>WSDL service (SOAP, stateful)</td><td>OrderService: CreateCart, AddToCart, RemoveFromCart, ViewCart</td>
                        <td>cartId (string), itemId (int), quantity (int), toppings (string), lineId (int)</td><td>string, CartSummary</td>
                        <td>Shopping cart stored in orders.xml on the server.</td>
                        <td><a href="#tryit-order">TryIt</a></td></tr>
                    <tr><td>Dennis Gibson</td><td>WSDL service (SOAP, stateful)</td><td>OrderService: PlaceOrder, GetOrder</td>
                        <td>cartId, customerName, deliveryZip (string); orderId (string)</td><td>OrderReceipt</td>
                        <td>Places an order with 8.6% tax and delivery fee (Phoenix metro only) and reads it back.</td>
                        <td><a href="#tryit-order">TryIt</a></td></tr>
                    <tr><td>Dennis Gibson</td><td>Member page features (A6)</td><td>Order food, order history, hotline</td>
                        <td>itemId, quantity (int), toppings, zip (string)</td><td>page</td>
                        <td>On the protected Member page: orders through OrderService with the cart id kept in the profile cookie, checks delivery weather (Weather5day), shows the hotline (Number2Words), and saves each order id in Member.xml.</td>
                        <td><a href="Member/MemberPage.aspx">Member page</a> (log in first)</td></tr>
                    <tr><td>Dennis Gibson</td><td>Local component (XML, A6)</td><td>MemberAccountStore: ChangePassword, AddOrder, GetOrderIds</td>
                        <td>username, currentPassword, newPassword, orderId (string)</td><td>string (error or null), bool, List&lt;string&gt;</td>
                        <td>Modify operations on Member.xml: self-service password change (new PattyCrypto hash) and member order history.</td>
                        <td><a href="Member/MemberPage.aspx">Member page</a> (log in first)</td></tr>

                    <!-- ===== Aarav Neogy: add your rows here (copy a row above) ===== -->
                    <tr class="member"><td colspan="7">Aarav Neogy</td></tr>
                    <tr><td>Aarav Neogy</td><td>ASP.NET User Control</td><td>Captcha.GenerateCode / VerifyCode</td><td>enteredCode (string)</td><td>string / bool</td>
                        <td>Generates and verifies a random CAPTCHA code stored in Session.</td>
                        <td><a href="#tryit-captcha">TryIt</a></td></tr>
                    <tr><td>Aarav Neogy</td><td>ASP.NET Session state</td><td>Delivery Preference Save / Load / Clear</td><td>preference (string)</td><td>string / confirmation</td>
                        <td>Stores, retrieves, and clears the current delivery preference in the user's ASP.NET Session.</td>
                        <td><a href="#tryit-session">TryIt</a></td></tr>
                    <tr><td>Aarav Neogy</td><td>WSDL service (SOAP)</td><td>WebDownload</td><td>url (string)</td><td>string</td>
                        <td>Downloads and returns the webpage content for the supplied URL using the original Assignment 3 WebDownload service.</td>
                        <td><a href="#tryit-webdownload">TryIt</a></td></tr>

                    <!-- ===== Ruchita Basavaraj Alur: add your rows here (copy a row above) ===== -->
                    <tr class="member"><td colspan="7">Ruchita Basavaraj Alur</td></tr>
                    <tr><td>Ruchita Basavaraj Alur</td><td>Global.asax event handlers</td><td>Application_Start / Session_Start</td><td>none (ASP.NET events)</td><td>void</td>
                        <td>Records the application start time and counts browser sessions in Application state.</td>
                        <td><a href="#tryit-global">TryIt</a></td></tr>
                    <tr><td>Ruchita Basavaraj Alur</td><td>ASP.NET Session state</td><td>SessionStateComponent.SaveLastViewedItem / GetLastViewedItem / ClearLastViewedItem</td>
                        <td>itemName (string)</td><td>void / string / void</td>
                        <td>Stores, retrieves and clears the last viewed menu item in the user's ASP.NET Session.</td>
                        <td><a href="#tryit-session-ruchita">TryIt</a></td></tr>
                    <tr><td>Ruchita Basavaraj Alur</td><td>WSDL service (SOAP)</td><td>DeliveryFeeCalculator.CalculateDeliveryFee</td>
                        <td>orderSubtotal (decimal), distanceMiles (decimal)</td><td>DeliveryFeeResult (IsAvailable, Fee, Message)</td>
                        <td>Calculates delivery availability and fee from the order subtotal and delivery distance (free over $40, unavailable beyond 8 miles).</td>
                        <td><a href="#tryit-delivery">TryIt</a></td></tr>
                </table>
            </div>

            <!-- ===================== Local component: CAPTCHA User Control ===================== -->
            <div class="service" id="tryit-captcha">
                <h2>Captcha (Local component: ASP.NET User Control)</h2>
                <p>This User Control generates a short random verification code, stores it in Session, and checks the value entered by the user.</p>
                <p class="meta">Operations: <span class="sig">GenerateCode()</span>, <span class="sig">VerifyCode(string enteredCode)</span></p>
                <uc:Captcha ID="captchaTryIt" runat="server" />
                <p class="hint">Test: enter the displayed code to receive a successful verification message. Select New code to replace it.</p>
            </div>

            <!-- ===================== Local component: PattyCrypto DLL (Dennis Gibson) ===================== -->
            <div class="service" id="tryit-hash">
                <h2>PattyCrypto.PasswordHasher (Local component: DLL, Dennis Gibson)</h2>
                <p>Hashing is normally invisible to users, so this section shows it working. Each Hash click uses a new random
                   salt, so the same password gives a different value every time, and every one of them still verifies.</p>
                <p class="meta">Operations: <span class="sig">string HashPassword(string password)</span>,
                   <span class="sig">bool VerifyPassword(string password, string storedValue)</span></p>
                <div class="row">
                    <label for="txtHashInput">Password:</label>
                    <asp:TextBox ID="txtHashInput" runat="server" Text="Cse445!" />
                    <asp:Button ID="btnHash" runat="server" Text="Hash" CssClass="btn" OnClick="btnHash_Click" />
                </div>
                <div class="row">
                    <label for="txtStoredHash">Stored value:</label>
                    <asp:TextBox ID="txtStoredHash" runat="server" Width="480px" />
                </div>
                <div class="row">
                    <label for="txtVerifyInput">Password to check:</label>
                    <asp:TextBox ID="txtVerifyInput" runat="server" Text="Cse445!" />
                    <asp:Button ID="btnVerify" runat="server" Text="Verify" CssClass="btn" OnClick="btnVerify_Click" />
                </div>
                <p class="hint">Test: hash Cse445!, then verify Cse445! (match) and cse445! (no match). Hash with an empty password shows an error.</p>
                <asp:Label ID="lblHashResult" runat="server" CssClass="out" Text="Result will appear here." />
            </div>

            <!-- ===================== Local component: Profile cookie (Dennis Gibson) ===================== -->
            <div class="service" id="tryit-cookie">
                <h2>ProfileCookie (Local component: Cookie, Dennis Gibson)</h2>
                <p>Saves your name, favorite item and open cart id in a 30-day browser cookie. Reload the page or come back later:
                   the greeting at the top, the Cart id box and the Customer name box are filled in from the cookie.
                   CreateCart (OrderService section) also saves the new cart id here automatically.</p>
                <div class="row"><label for="txtCookieName">Name:</label><asp:TextBox ID="txtCookieName" runat="server" Text="Sunny" /></div>
                <div class="row"><label for="txtCookieFav">Favorite item:</label><asp:TextBox ID="txtCookieFav" runat="server" Text="Classic Party Patty" /></div>
                <div class="row">
                    <asp:Button ID="btnCookieSave" runat="server" Text="Save cookie" CssClass="btn" OnClick="btnCookieSave_Click" />
                    <asp:Button ID="btnCookieLoad" runat="server" Text="Load cookie" CssClass="btn" OnClick="btnCookieLoad_Click" />
                    <asp:Button ID="btnCookieClear" runat="server" Text="Clear cookie" CssClass="btn" OnClick="btnCookieClear_Click" />
                </div>
                <p class="hint">Test: Save, then Load (values come back). Clear, then reload the page (greeting disappears) and Load (no cookie).</p>
                <asp:Label ID="lblCookieResult" runat="server" CssClass="out" Text="Result will appear here." />
            </div>

            <!-- ===================== Local component: Session state ===================== -->
            <div class="service" id="tryit-session">
                <h2>Session State (Local component: Session state, Aarav Neogy)</h2>
                <p>Stores a delivery preference in the current ASP.NET Session so it can be retrieved during later requests from this browser session.</p>
                <div class="row"><label for="txtSessionPreference">Delivery preference:</label><asp:TextBox ID="txtSessionPreference" runat="server" Text="Leave order at the front door" /></div>
                <div class="row">
                    <asp:Button ID="btnSessionSave" runat="server" Text="Save to Session" CssClass="btn" OnClick="btnSessionSave_Click" />
                    <asp:Button ID="btnSessionLoad" runat="server" Text="Load Session Value" CssClass="btn" OnClick="btnSessionLoad_Click" />
                    <asp:Button ID="btnSessionClear" runat="server" Text="Clear Session" CssClass="btn" OnClick="btnSessionClear_Click" />
                </div>
                <p class="hint">Test: save a preference, select Load Session Value to display it, then select Clear Session and load it again.</p>
                <asp:Label ID="lblSessionResult" runat="server" CssClass="out" Text="Result will appear here." />
            </div>

            <!-- ===================== WebDownload service (Aarav Neogy) ===================== -->
            <div class="service" id="tryit-webdownload">
                <h2>WebDownload (WSDL/SOAP service, Aarav Neogy)</h2>
                <p>Calls the original Assignment 3 WebDownload service, which accepts a URL and returns the downloaded webpage content.</p>
                <p class="meta">Operation: <span class="sig">string WebDownload(string url)</span></p>
                <div class="row">
                    <label for="txtWebDownloadUrl">URL:</label>
                    <asp:TextBox ID="txtWebDownloadUrl" runat="server" Text="https://example.com" />
                    <asp:Button ID="btnWebDownload" runat="server" Text="Invoke" CssClass="btn" OnClick="btnWebDownload_Click" />
                </div>
                <p class="hint">Test with a publicly accessible HTTP or HTTPS webpage URL.</p>
                <asp:Label ID="lblWebDownloadResult" runat="server" CssClass="out" Text="Result will appear here." />
            </div>

            <!-- ===================== Local component: Session state (Ruchita Basavaraj Alur) ===================== -->
            <div class="service" id="tryit-session-ruchita">
                <h2>SessionStateComponent (Local component: Session state, Ruchita Basavaraj Alur)</h2>
                <p>Saves the last viewed menu item for the current user in ASP.NET Session state, retrieves it, and clears it when requested.</p>
                <p class="meta">Operations: <span class="sig">SaveLastViewedItem(session, itemName)</span>, <span class="sig">GetLastViewedItem(session)</span>,
                   <span class="sig">ClearLastViewedItem(session)</span></p>
                <div class="row"><label for="txtSessionItem">Menu item:</label><asp:TextBox ID="txtSessionItem" runat="server" Text="Classic Party Patty" /></div>
                <div class="row">
                    <asp:Button ID="btnRuchitaSessionSave" runat="server" Text="Save Item" CssClass="btn" OnClick="btnRuchitaSessionSave_Click" />
                    <asp:Button ID="btnRuchitaSessionRetrieve" runat="server" Text="Retrieve Item" CssClass="btn" OnClick="btnRuchitaSessionRetrieve_Click" />
                    <asp:Button ID="btnRuchitaSessionClear" runat="server" Text="Clear Item" CssClass="btn" OnClick="btnRuchitaSessionClear_Click" />
                </div>
                <p class="hint">Test: Save "Classic Party Patty", Retrieve it, change the text box and Retrieve again (still the saved value), then Clear and Retrieve (nothing saved).</p>
                <asp:Label ID="lblRuchitaSessionResult" runat="server" CssClass="out" Text="Result will appear here." />
            </div>

            <!-- ===================== Local component: Global.asax (Ruchita Basavaraj Alur) ===================== -->
            <div class="service" id="tryit-global">
                <h2>Global.asax (Local component: application events, Ruchita Basavaraj Alur)</h2>
                <p>Global.asax handles application-level events. Application_Start runs once when the web application starts and
                   records the start time in Application state. Session_Start runs once for every new browser session and adds one
                   to a shared session counter (guarded with Application.Lock so two sessions cannot update it at the same time).</p>
                <p class="meta">Events: <span class="sig">void Application_Start(object sender, EventArgs e)</span>,
                   <span class="sig">void Session_Start(object sender, EventArgs e)</span></p>
                <div class="row">
                    <asp:Button ID="btnGlobalShow" runat="server" Text="Show Application state" CssClass="btn" OnClick="btnGlobalShow_Click" />
                    <asp:Button ID="btnGlobalNewSession" runat="server" Text="Start a new session" CssClass="btn" OnClick="btnGlobalNewSession_Click" />
                </div>
                <p class="hint">Test: select Show Application state (start time and session count appear). Select Start a new session, then
                   Show Application state again: the start time stays the same and the session count goes up by one.</p>
                <asp:Label ID="lblGlobalResult" runat="server" CssClass="out" Text="Result will appear here." />
            </div>

            <!-- ===================== DeliveryFeeCalculator service (Ruchita Basavaraj Alur) ===================== -->
            <div class="service" id="tryit-delivery">
                <h2>DeliveryFeeCalculator (WSDL/SOAP service, Ruchita Basavaraj Alur)</h2>
                <p>Calculates delivery charges from the order subtotal and the delivery distance.</p>
                <p class="meta">Operation: <span class="sig">DeliveryFeeResult CalculateDeliveryFee(decimal orderSubtotal, decimal distanceMiles)</span></p>
                <div class="row"><label for="txtDeliverySubtotal">Order subtotal ($):</label><asp:TextBox ID="txtDeliverySubtotal" runat="server" Text="25.00" /></div>
                <div class="row">
                    <label for="txtDeliveryDistance">Distance (miles):</label><asp:TextBox ID="txtDeliveryDistance" runat="server" Text="4" />
                    <asp:Button ID="btnCalculateDeliveryFee" runat="server" Text="Invoke" CssClass="btn" OnClick="btnCalculateDeliveryFee_Click" />
                </div>
                <p class="hint">Test: 25.00 and 4 miles gives $4.00. 45.00 gives free delivery. 25.00 and 10 miles is unavailable. -5 is rejected.</p>
                <asp:Label ID="lblDeliveryFeeResult" runat="server" CssClass="out" Text="Result will appear here." />
            </div>

            <!-- ===================== Required service 1: Number2Words (WSDL / SOAP) ===================== -->
            <p class="hint">The service sections below need the PattyPartyServices project running at the same time (Solution, Configure Startup Projects, Multiple startup projects).</p>
            <div class="service" id="tryit-n2w">
                <h2>Number2Words (WSDL/SOAP service, Dennis Gibson)</h2>
                <p>Converts a phone number into an easy-to-remember vanity string using the phone keypad letters.
                   Digits 0 and 1 stay as digits, toll-free and area code prefixes stay numeric, and the rest is
                   turned into real words (from a 25,000-word dictionary) or our own phrases like PATTY, PARTY and CSE445.</p>
                <p class="meta">Service URL: <asp:Label ID="lblN2WUrl" runat="server" /></p>
                <p class="meta">Operation: <span class="sig">string Number2Words(string number)</span></p>
                <div class="row">
                    <label for="txtNumber">Number:</label>
                    <asp:TextBox ID="txtNumber" runat="server" Text="1-800-728-897-2789" />
                    <asp:Button ID="btnNumber2Words" runat="server" Text="Invoke" CssClass="btn" OnClick="btnNumber2Words_Click" />
                </div>
                <p class="hint">Try: 18007288972789, 1-800-287-4377, 273445, (480) 727-2889</p>
                <asp:Label ID="lblN2WResult" runat="server" CssClass="out" Text="Result will appear here." />
            </div>

            <!-- ===================== Required service 2: Weather5day (RESTful) ===================== -->
            <div class="service" id="tryit-weather">
                <h2>Weather5day (RESTful service, Dennis Gibson)</h2>
                <p>Returns a 5-day forecast for a U.S. zip code with a delivery outlook (normal, rain delays, severe weather,
                   extreme heat). The service combines two public REST APIs: Zippopotam.us (zip to latitude/longitude) and the
                   National Weather Service (api.weather.gov forecast).</p>
                <p class="meta">Service URL: <asp:Label ID="lblWeatherUrl" runat="server" /></p>
                <p class="meta">Operation: <span class="sig">string[] Weather5day(string zipcode)</span>, HTTP GET, JSON response</p>
                <div class="row">
                    <label for="txtZip">Zip code:</label>
                    <asp:TextBox ID="txtZip" runat="server" Text="85281" />
                    <asp:Button ID="btnWeather" runat="server" Text="Invoke" CssClass="btn" OnClick="btnWeather_Click" />
                </div>
                <p class="meta">REST request sent: <asp:Label ID="lblWeatherCall" runat="server" /></p>
                <asp:Label ID="lblWeatherResult" runat="server" CssClass="out" Text="Result will appear here." />
            </div>

            <!-- ===================== Elective service: OrderService (WSDL / SOAP, stateful) ===================== -->
            <div class="service" id="tryit-order">
                <h2>OrderService (WSDL/SOAP service with state, Dennis Gibson)</h2>
                <p>Menu catalog, shopping cart and order placement for Patty Party. Carts and orders are stored in an XML file
                   (App_Data/orders.xml) on the server, and the menu is read from App_Data/menu.xml. Typical flow:
                   GetMenu, CreateCart, AddToCart (several times), ViewCart, PlaceOrder, GetOrder.</p>
                <p class="meta">Service URL: <asp:Label ID="lblOrderUrl" runat="server" /></p>

                <div class="op">
                    <h3>GetMenu</h3>
                    <p>Lists every menu item with its id and base price.</p>
                    <p class="meta">Operation: <span class="sig">MenuItem[] GetMenu()</span></p>
                    <asp:Button ID="btnGetMenu" runat="server" Text="Invoke" CssClass="btn" OnClick="btnGetMenu_Click" />
                    <asp:Label ID="lblMenuResult" runat="server" CssClass="out" Text="Result will appear here." />
                    <asp:GridView ID="gvMenu" runat="server" CssClass="grid" AutoGenerateColumns="False">
                        <Columns>
                            <asp:BoundField DataField="ItemId" HeaderText="Id" />
                            <asp:BoundField DataField="Name" HeaderText="Name" />
                            <asp:BoundField DataField="Category" HeaderText="Category" />
                            <asp:BoundField DataField="Price" HeaderText="Price" DataFormatString="{0:C}" />
                            <asp:CheckBoxField DataField="AllowsToppings" HeaderText="Toppings?" />
                            <asp:BoundField DataField="Description" HeaderText="Description" />
                        </Columns>
                    </asp:GridView>
                </div>

                <div class="op">
                    <h3>GetToppings</h3>
                    <p>Lists the toppings that can be added to burgers and sandwiches, with their extra price.</p>
                    <p class="meta">Operation: <span class="sig">Topping[] GetToppings()</span></p>
                    <asp:Button ID="btnGetToppings" runat="server" Text="Invoke" CssClass="btn" OnClick="btnGetToppings_Click" />
                    <asp:Label ID="lblToppingsResult" runat="server" CssClass="out" Text="Result will appear here." />
                    <asp:GridView ID="gvToppings" runat="server" CssClass="grid" AutoGenerateColumns="False">
                        <Columns>
                            <asp:BoundField DataField="Name" HeaderText="Topping" />
                            <asp:BoundField DataField="Price" HeaderText="Extra" DataFormatString="{0:C}" />
                        </Columns>
                    </asp:GridView>
                </div>

                <div class="op">
                    <h3>CreateCart</h3>
                    <p>Creates a new empty cart on the server and returns its id. The id is copied into the Cart id box below and saved in the profile cookie.</p>
                    <p class="meta">Operation: <span class="sig">string CreateCart()</span></p>
                    <asp:Button ID="btnCreateCart" runat="server" Text="Invoke" CssClass="btn" OnClick="btnCreateCart_Click" />
                    <asp:Label ID="lblCreateCartResult" runat="server" CssClass="out" Text="Result will appear here." />
                </div>

                <div class="op">
                    <h3>AddToCart / ViewCart / RemoveFromCart</h3>
                    <p>AddToCart validates the item, quantity (1 to 20) and toppings, prices the line and saves it in the cart.
                       ViewCart shows the cart. RemoveFromCart deletes one line by its line id.</p>
                    <p class="meta">Operation: <span class="sig">CartSummary AddToCart(string cartId, int itemId, int quantity, string toppings)</span></p>
                    <p class="meta">Operation: <span class="sig">CartSummary ViewCart(string cartId)</span></p>
                    <p class="meta">Operation: <span class="sig">CartSummary RemoveFromCart(string cartId, int lineId)</span></p>
                    <div class="row"><label for="txtCartId">Cart id:</label><asp:TextBox ID="txtCartId" runat="server" /></div>
                    <div class="row"><label for="txtItemId">Item id:</label><asp:TextBox ID="txtItemId" runat="server" Text="1" /></div>
                    <div class="row"><label for="txtQuantity">Quantity:</label><asp:TextBox ID="txtQuantity" runat="server" Text="2" /></div>
                    <div class="row"><label for="txtToppings">Toppings:</label><asp:TextBox ID="txtToppings" runat="server" Text="Cheese, Bacon" />
                        <span class="hint">comma-separated, may be empty</span></div>
                    <div class="row">
                        <asp:Button ID="btnAddToCart" runat="server" Text="Invoke AddToCart" CssClass="btn" OnClick="btnAddToCart_Click" />
                        <asp:Button ID="btnViewCart" runat="server" Text="Invoke ViewCart" CssClass="btn" OnClick="btnViewCart_Click" />
                    </div>
                    <div class="row"><label for="txtLineId">Line id:</label><asp:TextBox ID="txtLineId" runat="server" />
                        <asp:Button ID="btnRemoveFromCart" runat="server" Text="Invoke RemoveFromCart" CssClass="btn" OnClick="btnRemoveFromCart_Click" /></div>
                    <asp:Label ID="lblCartResult" runat="server" CssClass="out" Text="Result will appear here." />
                    <asp:GridView ID="gvCart" runat="server" CssClass="grid" AutoGenerateColumns="False">
                        <Columns>
                            <asp:BoundField DataField="LineId" HeaderText="Line" />
                            <asp:BoundField DataField="ItemId" HeaderText="Item" />
                            <asp:BoundField DataField="Name" HeaderText="Name" />
                            <asp:BoundField DataField="Toppings" HeaderText="Toppings" />
                            <asp:BoundField DataField="Quantity" HeaderText="Qty" />
                            <asp:BoundField DataField="UnitPrice" HeaderText="Each" DataFormatString="{0:C}" />
                            <asp:BoundField DataField="LineTotal" HeaderText="Line total" DataFormatString="{0:C}" />
                        </Columns>
                    </asp:GridView>
                </div>

                <div class="op">
                    <h3>PlaceOrder</h3>
                    <p>Turns the cart into an order: 8.6% sales tax, $3.99 delivery (free at $35+), Phoenix-area zips only
                       (850xx, 852xx, 853xx). The cart is closed after the order is placed.</p>
                    <p class="meta">Operation: <span class="sig">OrderReceipt PlaceOrder(string cartId, string customerName, string deliveryZip)</span></p>
                    <div class="row"><label for="txtCustomer">Customer name:</label><asp:TextBox ID="txtCustomer" runat="server" Text="Sunny" /></div>
                    <div class="row"><label for="txtDeliveryZip">Delivery zip:</label><asp:TextBox ID="txtDeliveryZip" runat="server" Text="85281" />
                        <span class="hint">uses the Cart id above</span></div>
                    <asp:Button ID="btnPlaceOrder" runat="server" Text="Invoke" CssClass="btn" OnClick="btnPlaceOrder_Click" />
                </div>

                <div class="op">
                    <h3>GetOrder</h3>
                    <p>Reads a placed order back from the server's XML file.</p>
                    <p class="meta">Operation: <span class="sig">OrderReceipt GetOrder(string orderId)</span></p>
                    <div class="row"><label for="txtOrderId">Order id:</label><asp:TextBox ID="txtOrderId" runat="server" Text="PP-1001" />
                        <asp:Button ID="btnGetOrder" runat="server" Text="Invoke" CssClass="btn" OnClick="btnGetOrder_Click" /></div>
                    <asp:Label ID="lblOrderResult" runat="server" CssClass="out" Text="PlaceOrder and GetOrder results appear here." />
                    <asp:GridView ID="gvOrderLines" runat="server" CssClass="grid" AutoGenerateColumns="False">
                        <Columns>
                            <asp:BoundField DataField="Name" HeaderText="Name" />
                            <asp:BoundField DataField="Toppings" HeaderText="Toppings" />
                            <asp:BoundField DataField="Quantity" HeaderText="Qty" />
                            <asp:BoundField DataField="UnitPrice" HeaderText="Each" DataFormatString="{0:C}" />
                            <asp:BoundField DataField="LineTotal" HeaderText="Line total" DataFormatString="{0:C}" />
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
