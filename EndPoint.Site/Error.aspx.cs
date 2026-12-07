using System;
using System.Data.SqlClient;

namespace EndPoint.Site
{
    public partial class Error : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string message = "Error occurred!";
                string script = $"alert('{message}'); window.location.href = 'Default.aspx';";

                ClientScript.RegisterStartupScript(this.GetType(), "SimplePopup", script, true);
            }
        }


    }
}