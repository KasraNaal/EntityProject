using System.Web.UI;

namespace EndPoint.Site.Component
{
    [ValidationProperty("Text")]
    public partial class CompareInput : System.Web.UI.UserControl
    {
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

        public string ControlToCompare
        {
            get => cvInput.ControlToCompare;
            set => cvInput.ControlToCompare = value;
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
    }
}