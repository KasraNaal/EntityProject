using EntityProject.Application.Exceptions;
using EntityProject.Application.UserManagment;
using System;
using EndPoint.Site.ToastNotification;
using System.Web;


namespace EndPoint.Site
{
    public partial class BasePage : System.Web.UI.Page
    {
        public IExceptionLogService exceptionLogService { get; set; }

        protected void TryCatchException(Action action)
        {
            try
            {
                action();
            }
            catch (AppException ex)
            {
                Toast.Error(this, ex.Message);
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            if (Session["Message"] is not null)
            {
                string message = Session["Message"].ToString();
                Session.Remove("Message");
                Toast.Success(this, message);
            }

            if (Session["ErrorMessage"] is not null)
            {
                string errorMessage = Session["ErrorMessage"].ToString();
                Session.Remove("ErrorMessage");
                Toast.Error(this, errorMessage);
            }

            if (Session["UnloggedExceptions"] is not null)
            {
                int unloggedException = (int)Session["UnloggedExceptions"];
                Session.Remove("UnloggedExceptions");
                Toast.Info(this, $"You have {unloggedException} unlogged exception(s)!");
            }
        }

        protected void RedirectTo(string url)
        {

            Response.Redirect(url, endResponse: false);
            HttpContext.Current.ApplicationInstance.CompleteRequest();
        }
    }
}