using System;

namespace EndPoint.Site
{
    public partial class Error : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string message = "Error occurred!";
                string script = $"alert('{message}'); setTimeout(function() {{ window.location.href = 'Default.aspx'; }}, 3000);";

                ClientScript.RegisterStartupScript(this.GetType(), "SimplePopup", script, true);
            }
        }
    }
}