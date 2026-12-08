using System.Web.UI;

namespace EndPoint.Site.Component
{
    [ValidationProperty("Text")]
    public partial class OptionalInput : UserControl
    {
        public string LabelTitle
        {
            get => lblTitle.Text;
            set => lblTitle.Text = value;
        }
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
    }
}