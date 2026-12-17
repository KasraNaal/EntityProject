using Autofac;
using Autofac.Integration.Web;
using EntityProject.Application.UserManagment;
using EntityProject.Domain.Entities;
using System;
using System.IO;
using System.Threading;
using System.Web;

namespace EndPoint.Site
{
    public partial class Error : System.Web.UI.Page
    {
        private static Timer _timer;
        private static readonly object _timerLock = new object();
        private static bool _isRunning = false;

        protected void Page_Load(object sender, EventArgs e)
        {
            Start();

            if (!IsPostBack)
            {
                string message = "Error occurred!";
                string script = $"alert('{message}'); setTimeout(function() {{ window.location.href = 'Users.aspx'; }}, 3000);";

                ClientScript.RegisterStartupScript(this.GetType(), "SimplePopup", script, true);
            }
        }

        public static void Start()
        {
            lock (_timerLock)
            {
                if (_timer is not null)
                    return;

                _timer = new Timer(_ => Run(), null, TimeSpan.FromSeconds(15), TimeSpan.FromSeconds(15));
            }
        }

        private static void Run()
        {
            lock (_timerLock)
            {
                if (_isRunning)
                    return;

                _isRunning = true;
            }

            try
            {
                var containerProvider = Global.StaticContainerProvider;
                if (containerProvider is null)
                    return;

                using (var scope = containerProvider.ApplicationContainer.BeginLifetimeScope())
                {
                    var logSercive = scope.Resolve<IExceptionLogService>();
                    logSercive.SyncLogToDatabase();
                }
            }
            catch
            {

            }
            finally
            {
                lock (_timerLock)
                    _isRunning = false;
            }
        }

        public static void Stop()
        {
            lock (_timerLock)
                if (_timer is not null)
                {
                    _timer.Dispose();
                    _timer = null;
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