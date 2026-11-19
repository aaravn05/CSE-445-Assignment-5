using System;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Xml.Linq;
using PattyCrypto;

namespace PattyPartyTryIt.Member
{
    public partial class Login : System.Web.UI.Page
    {
        private static readonly object MemberFileLock = new object();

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
