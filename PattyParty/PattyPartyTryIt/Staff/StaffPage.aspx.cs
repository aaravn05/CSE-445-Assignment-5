using System;
using System.Web;
using System.Web.Security;

namespace PattyPartyTryIt.Staff
{
    public partial class StaffPage : System.Web.UI.Page
    {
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

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            FormsAuthentication.SignOut();
            Response.Redirect("../Default.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }

        private bool IsStaffAuthenticated()
        {
            if (!Request.IsAuthenticated)
            {
                return false;
            }

            HttpCookie cookie = Request.Cookies[FormsAuthentication.FormsCookieName];
            if (cookie == null || string.IsNullOrEmpty(cookie.Value))
            {
                return false;
            }

            FormsAuthenticationTicket ticket = FormsAuthentication.Decrypt(cookie.Value);
            return ticket != null && !ticket.Expired && ticket.UserData == "Staff";
        }
    }
}
