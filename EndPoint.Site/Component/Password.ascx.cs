using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EndPoint.Site.Component
{
    [ValidationProperty("Text")]
    public partial class Password : System.Web.UI.UserControl
    {
        public string Text
        {
            get => txtbInput.Text;
            set => txtbInput.Text = value;
        }

        public string ValidationGroup
        {
            get => txtbInput.ValidationGroup;
            set => txtbInput.ValidationGroup = value;
        }

        public bool IsPassword
        {
            get => txtbInput.TextMode == TextBoxMode.Password;
            set
            {
                txtbInput.TextMode = value ? TextBoxMode.Password : TextBoxMode.SingleLine;
                btnToggleEye.Visible = value;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (btnToggleEye.Visible)
                btnToggleEye.Attributes["onclick"] = $"togglePassword('{txtbInput.ClientID}', this)";
        }
    }
}