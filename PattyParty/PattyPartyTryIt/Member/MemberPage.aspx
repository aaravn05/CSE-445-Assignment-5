<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="MemberPage.aspx.cs" Inherits="PattyPartyTryIt.Member.MemberPage" MaintainScrollPositionOnPostback="true" %>
<%--
  Member page (Assignment 6).
  Aarav Neogy: Forms authentication protection (Web.config denies anonymous users), welcome and log out.
  Dennis Gibson: password change, ordering (OrderService + Weather5day + profile cookie), order history
  saved in Member.xml, and the hotline from Number2Words.
--%>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Patty Party: Member Page</title>
    <style>
        body { font-family: "Segoe UI", Arial, sans-serif; background: #fff8ef; color: #2b2118; margin: 0; }
        .banner { background: #d9480f; color: #fff; padding: 18px 28px; }
        .wrap { max-width: 900px; margin: 0 auto; padding: 16px 20px 40px 20px; }
        .btn { background: #d9480f; color: #fff; border: 0; padding: 6px 14px; border-radius: 4px; cursor: pointer; }
        a { color: #b33c0c; }
        .box { background: #fff; border: 1px solid #f0d9c4; border-radius: 8px; padding: 16px 20px; margin: 18px 0; }
        .box h2 { margin-top: 0; color: #b33c0c; }
        .row { margin: 8px 0; }
        .row label { display: inline-block; min-width: 170px; }
        input[type=text], input[type=password], select { padding: 4px 6px; width: 240px; }
        .out { display: block; margin-top: 8px; padding: 8px 10px; background: #f6f6f6; border-left: 4px solid #d9480f; }
        .grid { border-collapse: collapse; margin-top: 8px; font-size: 14px; }
        .grid th, .grid td { border: 1px solid #e3cdb8; padding: 4px 8px; text-align: left; }
        .grid th { background: #fbe3cf; }
        .hint { font-size: 12px; color: #8a7562; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="banner"><h1>Patty Party Member Page</h1></div>
        <div class="wrap">
            <h2>Welcome, <asp:Label ID="lblUsername" runat="server" /></h2>
            <p>You are signed in to the Patty Party member area.
               Restaurant hotline: <b><asp:Label ID="lblHotline" runat="server" /></b></p>
            <p><asp:Button ID="btnLogout" runat="server" Text="Log out" CssClass="btn" OnClick="btnLogout_Click" /></p>

            <!-- Shown instead of the member sections when the logged-in account is not in Member.xml (e.g. staff). -->
            <asp:Label ID="lblNotMember" runat="server" CssClass="out" Visible="false"
                Text="Ordering, order history and password change are available to member accounts. Log in with a member account to use them." />

            <asp:Panel ID="pnlMember" runat="server">
                <!-- ===================== Order food (Dennis: OrderService + Weather5day + profile cookie) ===================== -->
                <div class="box">
                    <h2>Order food</h2>
                    <p>Your cart is kept on the server by the OrderService, and its id is remembered in your browser
                       (profile cookie), so the cart is still here when you come back.</p>
                    <div class="row"><label for="ddlItem">Menu item:</label><asp:DropDownList ID="ddlItem" runat="server" /></div>
                    <div class="row"><label for="txtQuantity">Quantity:</label><asp:TextBox ID="txtQuantity" runat="server" Text="1" Width="60px" /></div>
                    <div class="row"><label for="txtToppings">Toppings:</label><asp:TextBox ID="txtToppings" runat="server" />
                        <span class="hint">comma-separated, burgers and sandwiches only, e.g. Cheese, Bacon</span></div>
                    <asp:Button ID="btnAdd" runat="server" Text="Add to cart" CssClass="btn" OnClick="btnAdd_Click" />
                    <asp:Label ID="lblCart" runat="server" CssClass="out" Text="Your cart is empty." />
                    <asp:GridView ID="gvCart" runat="server" CssClass="grid" AutoGenerateColumns="False"
                                  DataKeyNames="LineId" OnRowCommand="gvCart_RowCommand">
                        <Columns>
                            <asp:BoundField DataField="Name" HeaderText="Item" />
                            <asp:BoundField DataField="Toppings" HeaderText="Toppings" />
                            <asp:BoundField DataField="Quantity" HeaderText="Qty" />
                            <asp:BoundField DataField="UnitPrice" HeaderText="Each" DataFormatString="{0:C}" />
                            <asp:BoundField DataField="LineTotal" HeaderText="Line total" DataFormatString="{0:C}" />
                            <asp:ButtonField CommandName="RemoveLine" Text="Remove" />
                        </Columns>
                    </asp:GridView>

                    <h3>Checkout</h3>
                    <div class="row"><label for="txtZip">Delivery zip:</label><asp:TextBox ID="txtZip" runat="server" Text="85281" Width="80px" />
                        <asp:Button ID="btnWeather" runat="server" Text="Check delivery weather" CssClass="btn" OnClick="btnWeather_Click" />
                        <asp:Button ID="btnPlaceOrder" runat="server" Text="Place order" CssClass="btn" OnClick="btnPlaceOrder_Click" /></div>
                    <p class="hint">Delivery is available in Phoenix-area zips (850xx, 852xx, 853xx).</p>
                    <asp:Label ID="lblCheckout" runat="server" CssClass="out" Visible="false" />
                </div>

                <!-- ===================== Order history (Dennis: Member.xml + OrderService.GetOrder) ===================== -->
                <div class="box">
                    <h2>Your orders</h2>
                    <asp:Label ID="lblNoOrders" runat="server" Text="You have not placed an order yet." />
                    <asp:DropDownList ID="ddlOrders" runat="server" />
                    <asp:Button ID="btnViewOrder" runat="server" Text="View order" CssClass="btn" OnClick="btnViewOrder_Click" />
                    <asp:Label ID="lblOrderDetails" runat="server" CssClass="out" Visible="false" />
                </div>

                <!-- ===================== Change password (Dennis: modifies Member.xml with PattyCrypto) ===================== -->
                <div class="box">
                    <h2>Change password</h2>
                    <div class="row"><label for="txtCurrent">Current password:</label><asp:TextBox ID="txtCurrent" runat="server" TextMode="Password" /></div>
                    <div class="row"><label for="txtNew">New password:</label><asp:TextBox ID="txtNew" runat="server" TextMode="Password" /></div>
                    <div class="row"><label for="txtNewConfirm">Confirm new password:</label><asp:TextBox ID="txtNewConfirm" runat="server" TextMode="Password" /></div>
                    <asp:Button ID="btnChangePassword" runat="server" Text="Change password" CssClass="btn" OnClick="btnChangePassword_Click" />
                    <asp:Label ID="lblPasswordResult" runat="server" CssClass="out" Visible="false" />
                </div>
            </asp:Panel>

            <p><a href="Signup.aspx">Create another member account</a></p>
            <p><a href="../Default.aspx">Back to the Default page</a></p>
        </div>
    </form>
</body>
</html>
