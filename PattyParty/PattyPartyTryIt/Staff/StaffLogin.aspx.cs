using System;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Xml.Linq;
using PattyCrypto;

namespace PattyPartyTryIt.Staff
{
    /// <summary>
    /// Staff login page. Staff accounts are added by the administrator to App_Data/Staff.xml
    /// (passwords stored as PattyCrypto salted hashes). The test account is TA / Cse445!.
    /// A successful login issues a Forms authentication ticket whose UserData is "Staff",
    /// which StaffPage.aspx checks before showing its content.
    /// </summary>
    public partial class StaffLogin : System.Web.UI.Page
    {
        /// <summary>Serializes reads of Staff.xml with other requests in this page.</summary>
        private static readonly object StaffFileLock = new object();

        /// <summary>A staff member who is already logged in skips this page and goes to the Staff page.</summary>
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && StaffPage.HasStaffTicket(Request))
            {
                Response.Redirect("StaffPage.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
        }

        /// <summary>Verifies the staff credentials and issues a Forms ticket marked with the Staff role.</summary>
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
                lock (StaffFileLock)
                {
                    passwordHash = FindPasswordHash(username);
                }

                if (passwordHash == null || !PasswordHasher.VerifyPassword(password, passwordHash))
                {
                    lblLoginResult.Text = "Invalid username or password.";
                    return;
                }

                DateTime issuedAt = DateTime.UtcNow;
                FormsAuthenticationTicket ticket = new FormsAuthenticationTicket(
                    1,
                    username,
                    issuedAt,
                    issuedAt.AddMinutes(30),
                    false,
                    "Staff",
                    FormsAuthentication.FormsCookiePath);
                string encryptedTicket = FormsAuthentication.Encrypt(ticket);
                Response.Cookies.Add(new HttpCookie(FormsAuthentication.FormsCookieName, encryptedTicket));
                Response.Redirect("StaffPage.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (Exception ex)
            {
                lblLoginResult.Text = "Unable to sign in: " + HttpUtility.HtmlEncode(ex.Message);
            }
        }

        /// <summary>Returns the stored "salt:hash" for a username in Staff.xml, or null if there is no such staff member.</summary>
        private string FindPasswordHash(string username)
        {
            string path = Server.MapPath("~/App_Data/Staff.xml");
            if (!File.Exists(path))
            {
                return null;
            }

            XDocument document = XDocument.Load(path);
            if (document.Root == null || document.Root.Name != "Staff")
            {
                throw new InvalidDataException("Staff.xml must contain a Staff root element.");
            }

            XElement staffMember = document.Root.Elements("Member")
                .FirstOrDefault(item => string.Equals(
                    (string)item.Attribute("username"), username, StringComparison.OrdinalIgnoreCase));
            return staffMember == null ? null : (string)staffMember.Attribute("passwordHash");
        }
    }
}
