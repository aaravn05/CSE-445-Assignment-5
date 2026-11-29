<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="Captcha.ascx.cs" Inherits="PattyPartyTryIt.Components.Captcha" %>

<div class="row">
    <label for="txtCaptchaInput">Verification code:</label>
    <asp:Label ID="lblCaptchaCode" runat="server" CssClass="sig" />
    <asp:Button ID="btnRefreshCaptcha" runat="server" Text="New code" CssClass="btn" OnClick="btnRefreshCaptcha_Click" CausesValidation="false" />
</div>
<div class="row">
    <label for="txtCaptchaInput">Enter the code:</label>
    <asp:TextBox ID="txtCaptchaInput" runat="server" />
    <asp:Button ID="btnVerifyCaptcha" runat="server" Text="Verify" CssClass="btn" OnClick="btnVerifyCaptcha_Click" />
</div>
<asp:Label ID="lblCaptchaResult" runat="server" CssClass="out" Text="Enter the displayed code and select Verify." />
