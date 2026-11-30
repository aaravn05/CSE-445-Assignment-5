using System;
using System.Web;
using System.Web.Security;

namespace PattyPartyTryIt.Staff
{
    /// <summary>
    /// Staff page, visible only to staff. Web.config denies anonymous users (Forms authentication
    /// redirects them to the login page), and this page also requires the "Staff" role in the Forms
    /// ticket, so a logged-in member who is not staff is sent to the Staff login.
    /// </summary>
    public partial class StaffPage : System.Web.UI.Page
    {
        /// <summary>Redirects non-staff users to the Staff login, otherwise shows the staff name.</summary>
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsStaffAuthenticated())
            {
                Response.Redirect("StaffLogin.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (!IsPostBack)
            {
                lblUsername.Text = HttpUtility.HtmlEncode(User.Identity.Name);
            }
        }

        /// <summary>Signs the staff member out and returns to the public Default page.</summary>
        protected void btnLogout_Click(object sender, EventArgs e)
        {
            FormsAuthentication.SignOut();
            Response.Redirect("../Default.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }

        /// <summary>True if the current user is authenticated with a staff ticket.</summary>
        private bool IsStaffAuthenticated()
        {
            return Request.IsAuthenticated && HasStaffTicket(Request);
        }

        /// <summary>
        /// True if the request carries a valid, unexpired Forms ticket whose UserData is "Staff".
        /// Shared with StaffLogin so a logged-in staff member skips the login page.
        /// </summary>
        public static bool HasStaffTicket(HttpRequest request)
        {
            HttpCookie cookie = request.Cookies[FormsAuthentication.FormsCookieName];
            if (cookie == null || string.IsNullOrEmpty(cookie.Value))
            {
                return false;
            }

            try
            {
                FormsAuthenticationTicket ticket = FormsAuthentication.Decrypt(cookie.Value);
                return ticket != null && !ticket.Expired && ticket.UserData == "Staff";
            }
            catch (Exception)
            {
                // A damaged or old cookie cannot be decrypted: treat it as not logged in.
                return false;
            }
        }
    }
}
