using Autofac;
using Autofac.Integration.Web;
using EntityProject.Application.UserManagment;
using EntityProject.Domain.Entities;
using System;
using System.IO;
using System.Web;

namespace EndPoint.Site
{
    public partial class Error : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string message = "Error occurred!";
                string script = $"alert('{message}'); setTimeout(function() {{ window.location.href = 'Users.aspx'; }}, 3000);";

                ClientScript.RegisterStartupScript(this.GetType(), "SimplePopup", script, true);
            }
        }

        public static void SaveException(Exception exception)
        {
            try
            {
                var context = HttpContext.Current;

                if (context == null || exception == null)
                    return;

                if (context.Request.Url.AbsolutePath.EndsWith("Error.aspx", StringComparison.OrdinalIgnoreCase))
                    return;

                var containerProvider = ((IContainerProviderAccessor)context.ApplicationInstance).ContainerProvider;
                var createLog = containerProvider.RequestLifetime.Resolve<IExceptionLogService>();

                createLog.LogException(new Log
                {
                    ExceptionType = exception.GetType().FullName,
                    Message = exception.Message,
                    StackTrace = exception.ToString(),
                    CreatedAt = DateTime.Now
                });
            }
            catch (Exception ex)
            {
                string folderPath = HttpContext.Current?.Server.MapPath("~/Errors");

                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                string fileName = $"{DateTime.Now:yyyy-MM-dd_HH-mm-ss-fff}ـSystemException.txt";
                string filePath = Path.Combine(folderPath, fileName);

                string exceptionDetails = $@"Date: {DateTime.Now:yyyy-MM-dd_HH-mm-ss-fff}
                                         Exception Type: {ex.GetType().Name}
                                         Message: {ex.Message}
                                         StackTrace: {ex.StackTrace}";

                File.WriteAllText(filePath, exceptionDetails);


                string appExceptionFileName = $"{DateTime.Now:yyyy-MM-dd_HH-mm-ss-fff}_App.txt";
                string appExceptionFilePath = Path.Combine(folderPath, appExceptionFileName);

                string appExceptionDetails = $@"Date: {DateTime.Now:yyyy-MM-dd_HH-mm-ss-fff}
                                         Exception Type: {exception.GetType().Name}
                                         Message: {exception.Message}
                                         StackTrace: {exception.StackTrace}";

                File.WriteAllText(appExceptionFilePath, appExceptionDetails);
            }
        }
    }
}