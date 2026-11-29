<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="PattyPartyTryIt.Member.Login" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Patty Party: Member Login</title>
    <style>
        body { font-family: "Segoe UI", Arial, sans-serif; background: #fff8ef; color: #2b2118; margin: 0; }
        .banner { background: #d9480f; color: #fff; padding: 18px 28px; }
        .banner h1 { margin: 0; font-size: 28px; }
        .wrap { max-width: 800px; margin: 0 auto; padding: 16px 20px 40px 20px; }
        .service { background: #fff; border: 1px solid #f0d9c4; border-radius: 8px; padding: 16px 20px; margin: 18px 0; }
        .service h2 { margin-top: 0; color: #b33c0c; }
        .row { margin: 8px 0; }
        .row label { display: inline-block; min-width: 130px; }
        input[type=text], input[type=password] { padding: 4px 6px; width: 220px; }
        .btn { background: #d9480f; color: #fff; border: 0; padding: 6px 14px; border-radius: 4px; cursor: pointer; }
        .out { display: block; margin-top: 8px; padding: 8px 10px; background: #f6f6f6; border-left: 4px solid #d9480f; white-space: pre-wrap; }
        a { color: #b33c0c; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="banner">
            <h1>Patty Party Member Login</h1>
        </div>
        <div class="wrap">
            <div class="service">
                <h2>Sign in</h2>
                <div class="row"><label for="txtUsername">Username:</label><asp:TextBox ID="txtUsername" runat="server" /></div>
                <div class="row"><label for="txtPassword">Password:</label><asp:TextBox ID="txtPassword" runat="server" TextMode="Password" /></div>
                <div class="row">
                    <asp:Button ID="btnLogin" runat="server" Text="Login" CssClass="btn" OnClick="btnLogin_Click" />
                </div>
                <asp:Label ID="lblLoginResult" runat="server" CssClass="out" Text="Enter your member credentials." />
            </div>
            <p><a href="Signup.aspx">Create a member account</a> | <a href="../Default.aspx">Back to the Default page</a></p>
        </div>
    </form>
</body>
</html>
