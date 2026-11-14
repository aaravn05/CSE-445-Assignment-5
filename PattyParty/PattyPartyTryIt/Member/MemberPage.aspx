<%@ Page Language="C#" %>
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
    </style>
</head>
<body>
    <div class="banner"><h1>Patty Party Member Page</h1></div>
    <div class="wrap">
        <p>Registered customers will sign up here (with a captcha), log in, and manage their cart and order history. Accounts are stored in Member.xml with passwords hashed by the PattyCrypto DLL.</p>
        <p><b>Coming in Assignment 6.</b></p>
        <p><a href="../Default.aspx">Back to the Default page</a></p>
    </div>
</body>
</html>
