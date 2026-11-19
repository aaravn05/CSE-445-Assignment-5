using System;
using System.IO;
using System.Linq;
using System.Web;
using System.Xml.Linq;
using PattyCrypto;

namespace PattyPartyTryIt.Member
{
    public partial class Signup : System.Web.UI.Page
    {
        private static readonly object MemberFileLock = new object();

        private string MemberFilePath
        {
            get { return Server.MapPath("~/App_Data/Member.xml"); }
        }

        protected void btnSignup_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(confirmPassword))
            {
                lblSignupResult.Text = "Username, password, and confirmation are required.";
                return;
            }

            if (!string.Equals(password, confirmPassword, StringComparison.Ordinal))
            {
                lblSignupResult.Text = "The passwords do not match.";
                return;
            }

            if (!captchaSignup.VerifyInput())
            {
                lblSignupResult.Text = "Complete the CAPTCHA before creating an account.";
                return;
            }

            try
            {
                lock (MemberFileLock)
                {
                    XDocument document = LoadMemberDocument();
                    bool duplicate = document.Root.Elements("Member")
                        .Any(member => string.Equals((string)member.Attribute("username"), username, StringComparison.OrdinalIgnoreCase));
                    if (duplicate)
                    {
                        lblSignupResult.Text = "That username is already registered.";
                        return;
                    }

                    string passwordHash = PasswordHasher.HashPassword(password);
                    document.Root.Add(new XElement("Member",
                        new XAttribute("username", username),
                        new XAttribute("passwordHash", passwordHash)));
                    document.Save(MemberFilePath);
                }

                txtPassword.Text = string.Empty;
                txtConfirmPassword.Text = string.Empty;
                lblSignupResult.Text = "Account created for " + HttpUtility.HtmlEncode(username) + ".";
            }
            catch (Exception ex)
            {
                lblSignupResult.Text = "Unable to create the account: " + HttpUtility.HtmlEncode(ex.Message);
            }
        }

        private XDocument LoadMemberDocument()
        {
            if (!File.Exists(MemberFilePath))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(MemberFilePath));
                return new XDocument(new XElement("Members"));
            }

            XDocument document = XDocument.Load(MemberFilePath);
            if (document.Root == null || document.Root.Name != "Members")
            {
                throw new InvalidDataException("Member.xml must contain a Members root element.");
            }

            return document;
        }
    }
}
