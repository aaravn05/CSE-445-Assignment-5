<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="MemberPage.aspx.cs" Inherits="PattyPartyTryIt.Member.MemberPage" %>
<%--
  Member page placeholder (Assignment 5).
  The Default page must already link to this page in Assignment 5. The real page, with
  Forms authentication and access control, is built in Assignment 6.
--%>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <meta charset="utf-8" />
    <title>Patty Party: Member Page</title>
    <style>
        body { font-family: "Segoe UI", Arial, sans-serif; background: #fff8ef; color: #2b2118; margin: 0; }
        .banner { background: #d9480f; color: #fff; padding: 18px 28px; }
        .wrap { max-width: 800px; margin: 0 auto; padding: 16px 20px; }
        .btn { background: #d9480f; color: #fff; border: 0; padding: 6px 14px; border-radius: 4px; cursor: pointer; }
        a { color: #b33c0c; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="banner"><h1>Patty Party Member Page</h1></div>
        <div class="wrap">
            <h2>Welcome, <asp:Label ID="lblUsername" runat="server" /></h2>
            <p>You are signed in to the Patty Party member area.</p>
            <p><asp:Button ID="btnLogout" runat="server" Text="Log out" CssClass="btn" OnClick="btnLogout_Click" /></p>
            <p><a href="Signup.aspx">Create another member account</a></p>
            <p><a href="../Default.aspx">Back to the Default page</a></p>
        </div>
    </form>
</body>
</html>
