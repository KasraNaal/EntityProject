using Autofac;
using Autofac.Integration.Web;
using EntityProject.Application.UserManagment;
using EntityProject.Domain.Entities;
using System;
using System.IO;
using System.Web;

namespace EndPoint.Site.Helper
{
    public static class ExceptionLogHelper
    {
        public static void ExceptionHelper(Exception exception)
        {
            var context = HttpContext.Current;
            if (context == null || exception == null) return;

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

            string folderPath = context.Server.MapPath("~/Errors");

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            string fileName = $"{DateTime.Now:yyyy-MM-dd_HH-mm-ss-fff}.txt";
            string filePath = Path.Combine(folderPath, fileName);

            string exceptionDetails = $@"Date: {DateTime.Now:yyyy-MM-dd_HH-mm-ss-fff}
                                         Exception Type: {exception.GetType().Name}
                                         Message: {exception.Message}
                                         StackTrace: {exception.StackTrace}";

            File.WriteAllText(filePath, exceptionDetails);

            context.Response.Redirect("/Error.aspx", false);
            context.ApplicationInstance.CompleteRequest();
        }
    }
}