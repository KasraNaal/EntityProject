using Autofac;
using Autofac.Integration.Web;
using EntityProject.Application.UserManagment;
using EntityProject.Domain.Entities;
using System;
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
        }
    }
}