using System;
using System.Web.UI;

namespace EndPoint.Site.Component
{
    [ValidationProperty("Text")]
    public partial class CompareInput : System.Web.UI.UserControl
    {
        public string ControlToCompare { get; set; }
        
        public string LabelTitle
        {
            get => lblTitle.Text;
            set => lblTitle.Text = value;
        }

        public string Text
        {
            get => ucPassword.Text;
            set => ucPassword.Text = value;
        }

        public bool IsPassword
        {
            get => ucPassword.IsPassword;
            set => ucPassword.IsPassword = value;
        }


        public string RequiredErrorMessage
        {
            get => rfvInput.ErrorMessage;
            set => rfvInput.ErrorMessage = value;
        }

        public string CompareErrorMessage
        {
            get => cvInput.ErrorMessage;
            set => cvInput.ErrorMessage = value;
        }

        public string ValidationGroup
        {
            get => ucPassword.ValidationGroup;
            set
            {
                ucPassword.ValidationGroup = value;
                rfvInput.ValidationGroup = value;
                cvInput.ValidationGroup = value;
            }
        }

        protected override void OnPreRender(EventArgs e)
        {
            if (!string.IsNullOrEmpty(ControlToCompare))
            {
                Control targetControl = NamingContainer?.FindControl(ControlToCompare) ?? Page?.FindControl(ControlToCompare);

                if (targetControl is not null)
                {
                    Control ucp = targetControl.FindControl("ucPassword");
                    Control realTextBox = ucp?.FindControl("txtbInput") ?? targetControl.FindControl("txtbInput");
                    
                    if (realTextBox is not null)
                    {
                        cvInput.ControlToCompare = "../" + targetControl.ID + "$" + realTextBox.ID;
                    }

                    else
                    {
                        cvInput.ControlToCompare = "../" + targetControl.ID + "$" + realTextBox.ID;
                    }
                }
            }

            base.OnPreRender(e);
        }
    }
}