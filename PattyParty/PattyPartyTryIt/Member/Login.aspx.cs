using System;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Xml.Linq;
using PattyCrypto;

namespace PattyPartyTryIt.Member
{
    /// <summary>
    /// Member login page (Forms authentication). Checks the username and password against the salted
    /// hashes in App_Data/Member.xml using the PattyCrypto DLL, then issues the Forms authentication cookie.
    /// This is also the Forms loginUrl, so protected pages redirect anonymous users here automatically.
    /// </summary>
    public partial class Login : System.Web.UI.Page
    {
        /// <summary>Serializes reads of Member.xml with other requests in this page.</summary>
        private static readonly object MemberFileLock = new object();

        /// <summary>
        /// Login redirection rules:
        ///   - a visitor sent here from the Staff page goes to the Staff login instead;
        ///   - a user who is already logged in never sees this page and goes straight to the Member page.
        /// </summary>
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                return;
            }

            string returnUrl = Request.QueryString["ReturnUrl"] ?? "";
            if (returnUrl.IndexOf("/Staff/", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                Response.Redirect("~/Staff/StaffLogin.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (Request.IsAuthenticated)
            {
                Response.Redirect("~/Member/MemberPage.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
        }

        /// <summary>Verifies the entered credentials and signs the member in.</summary>
        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblLoginResult.Text = "Username and password are required.";
                return;
            }

            try
            {
                string passwordHash;
                lock (MemberFileLock)
                {
                    passwordHash = FindPasswordHash(username);
                }

                if (passwordHash == null || !PasswordHasher.VerifyPassword(password, passwordHash))
                {
                    lblLoginResult.Text = "Invalid username or password.";
                    return;
                }

                FormsAuthentication.SetAuthCookie(username, false);
                Response.Redirect("MemberPage.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (Exception ex)
            {
                lblLoginResult.Text = "Unable to sign in: " + HttpUtility.HtmlEncode(ex.Message);
            }
        }

        /// <summary>Returns the stored "salt:hash" for a username in Member.xml, or null if there is no such member.</summary>
        private string FindPasswordHash(string username)
        {
            string path = Server.MapPath("~/App_Data/Member.xml");
            if (!File.Exists(path))
            {
                return null;
            }

            XDocument document = XDocument.Load(path);
            if (document.Root == null || document.Root.Name != "Members")
            {
                throw new InvalidDataException("Member.xml must contain a Members root element.");
            }

            XElement member = document.Root.Elements("Member")
                .FirstOrDefault(item => string.Equals(
                    (string)item.Attribute("username"), username, StringComparison.OrdinalIgnoreCase));
            return member == null ? null : (string)member.Attribute("passwordHash");
        }
    }
}
