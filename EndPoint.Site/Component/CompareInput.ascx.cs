using System.Web.UI;
using System.Web.UI.WebControls;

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

        protected void cvInput_ServerValidate(object source, ServerValidateEventArgs args)
        {
            if (string.IsNullOrEmpty(ControlToCompare))
            {
                args.IsValid = true;
                return;
            }

            Control targetControl = NamingContainer?.FindControl(ControlToCompare) ?? Page?.FindControl(ControlToCompare);

            if (targetControl is ValidateInput validateInput)
            {
                args.IsValid = (args.Value == validateInput.Text);
            }
            else if (targetControl is ITextControl textControl)
            {
                args.IsValid = (args.Value == textControl.Text);
            }
            else
            {
                args.IsValid = false;
            }
        }
    }
}