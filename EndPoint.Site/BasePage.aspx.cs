using EndPoint.Site.Extensions;
using EntityProject.Application.Exceptions;
using EntityProject.Application.UserManagment;
using System;
using System.Web.UI.WebControls;

namespace EndPoint.Site
{
    public partial class BasePage : System.Web.UI.Page
    {
        public IExceptionLogService exceptionLogService { get; set; }

        protected void TryCatchException(Action action, Label label)
        {
            try
            {
                action();
            }
            catch (AppException ex)
            {
                label.ShowError(ex.Message);
            }
        }
    }
}