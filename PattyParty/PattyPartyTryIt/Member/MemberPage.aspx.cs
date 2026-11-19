using System;
using System.Web;
using System.Web.Security;

namespace PattyPartyTryIt.Member
{
    public partial class MemberPage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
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
    }
}
