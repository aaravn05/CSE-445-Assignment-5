<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="StaffLogin.aspx.cs" Inherits="PattyPartyTryIt.Staff.StaffLogin" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Patty Party Staff Login</title>
</head>
<body>
    <form id="form1" runat="server">
        <h1>Staff Login</h1>
        <p>
            <asp:Label ID="lblUsername" runat="server" AssociatedControlID="txtUsername" Text="Username" />
            <asp:TextBox ID="txtUsername" runat="server" />
        </p>
        <p>
            <asp:Label ID="lblPassword" runat="server" AssociatedControlID="txtPassword" Text="Password" />
            <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" />
        </p>
        <p><asp:Button ID="btnLogin" runat="server" Text="Log in" OnClick="btnLogin_Click" /></p>
        <p><asp:Label ID="lblLoginResult" runat="server" /></p>
        <p><a href="../Default.aspx">Back to the Default page</a></p>
    </form>
</body>
</html>
