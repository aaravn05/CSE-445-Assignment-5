<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="StaffPage.aspx.cs" Inherits="PattyPartyTryIt.Staff.StaffPage" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Patty Party: Staff Page</title>
    <style>
        body { font-family: "Segoe UI", Arial, sans-serif; background: #fff8ef; color: #2b2118; margin: 0; }
        .banner { background: #d9480f; color: #fff; padding: 18px 28px; }
        .wrap { max-width: 800px; margin: 0 auto; padding: 16px 20px; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="banner"><h1>Patty Party Staff Page</h1></div>
        <div class="wrap">
            <p>Welcome, <asp:Label ID="lblUsername" runat="server" />.</p>
            <p><asp:Button ID="btnLogout" runat="server" Text="Log out" OnClick="btnLogout_Click" /></p>
            <p><a href="../Default.aspx">Back to the Default page</a></p>
        </div>
    </form>
</body>
</html>
