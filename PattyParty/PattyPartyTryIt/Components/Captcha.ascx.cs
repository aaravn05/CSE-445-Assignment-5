using System;
using System.Text;

namespace PattyPartyTryIt.Components
{
    public partial class Captcha : System.Web.UI.UserControl
    {
        private const string SessionKey = "PattyParty.Captcha.Value";
        private const string Characters = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
        private static readonly Random Random = new Random();
        private static readonly object RandomLock = new object();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CreateCaptcha();
            }
        }

        protected void btnRefreshCaptcha_Click(object sender, EventArgs e)
        {
            CreateCaptcha();
            txtCaptchaInput.Text = string.Empty;
            lblCaptchaResult.Text = "A new verification code was generated.";
        }

        protected void btnVerifyCaptcha_Click(object sender, EventArgs e)
        {
            VerifyInput();
        }

        /// <summary>Checks the current CAPTCHA input and returns whether it matches the Session value.</summary>
        public bool VerifyInput()
        {
            string expected = Session[SessionKey] as string;
            string entered = txtCaptchaInput.Text.Trim();
            bool valid = !string.IsNullOrEmpty(expected) &&
                         string.Equals(expected, entered, StringComparison.OrdinalIgnoreCase);

            lblCaptchaResult.Text = valid
                ? "Verification successful."
                : "Verification failed. Enter the displayed code or select New code.";
            return valid;
        }

        private void CreateCaptcha()
        {
            var code = new StringBuilder(6);
            lock (RandomLock)
            {
                for (int i = 0; i < 6; i++)
                {
                    code.Append(Characters[Random.Next(Characters.Length)]);
                }
            }

            string value = code.ToString();
            Session[SessionKey] = value;
            lblCaptchaCode.Text = value;
        }
    }
}
