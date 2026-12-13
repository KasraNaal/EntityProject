using System.Web.UI;

namespace EndPoint.Site.Component
{
    [ValidationProperty("Text")]
    public partial class ValidateInput : UserControl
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

        public bool IsRequired
        {
            get => rfvInput.Enabled;
            set => rfvInput.Enabled = value;
        }


        public string RequiredErrorMessage
        {
            get => rfvInput.ErrorMessage;
            set => rfvInput.ErrorMessage = value;
        }
        public string RegexPattern
        {
            get => revInput.ValidationExpression;
            set => revInput.ValidationExpression = value;
        }
        public string RegexErrorMessage
        {
            get => revInput.ErrorMessage;
            set => revInput.ErrorMessage = value;
        }

        public string ValidationGroup
        {
            get => ucPassword.ValidationGroup;
            set
            {
                ucPassword.ValidationGroup = value;
                rfvInput.ValidationGroup = value;
                revInput.ValidationGroup = value;
            }
        }
    }
}