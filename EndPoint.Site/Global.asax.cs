using Autofac;
using Autofac.Integration.Web;
using EndPoint.Site.Helper;
using EntityProject.Application.Interface;
using EntityProject.Application.PersonManagment;
using EntityProject.Application.UserManagment;
using EntityProject.Persistence.Context;
using EntityProject.Persistence.DataAccess;
using System;
using System.IO;


namespace EndPoint.Site
{
    public class Global : System.Web.HttpApplication, IContainerProviderAccessor
    {
        public static IContainerProvider containerProvider;
        public IContainerProvider ContainerProvider
        {
            get
            {
                return containerProvider;
            }
        }

        protected void Application_Start(object sender, EventArgs e)
        {
            var builder = new ContainerBuilder();

            builder.RegisterType<DataBaseContext>().As<IDb>().InstancePerLifetimeScope();
            builder.RegisterType<UserRegisterService>().As<IUserRegisterService>().InstancePerLifetimeScope();
            builder.RegisterType<Validation>().As<IUserValidation>().InstancePerLifetimeScope();
            builder.RegisterType<UserDataAccess>().As<IUserDataAccess>().InstancePerLifetimeScope();
            builder.RegisterType<SearchUsers>().As<ISearchUsers>().InstancePerLifetimeScope();
            builder.RegisterType<GetUserById>().As<IGetUserById>().InstancePerLifetimeScope();
            builder.RegisterType<UpdateUser>().As<IUpdateUser>().InstancePerLifetimeScope();
            builder.RegisterType<SearchPerson>().As<ISearchPerson>().InstancePerLifetimeScope();
            builder.RegisterType<Delete>().As<IDeleteUser>().InstancePerLifetimeScope();
            builder.RegisterType<UserExist>().As<IIsUserExist>().InstancePerLifetimeScope();
            builder.RegisterType<PersonDataAccess>().As<IPersonDataAccess>().InstancePerLifetimeScope();
            builder.RegisterType<EntityProject.Application.UserManagment.Login>().As<ILogin>().InstancePerLifetimeScope();
            builder.RegisterType<ExceptionLogDataAccess>().As<IExceptionLogDataAccess>().InstancePerLifetimeScope();
            builder.RegisterType<ExceptionLogService>().As<IExceptionLogService>().InstancePerLifetimeScope();

            var container = builder.Build();

            containerProvider = new ContainerProvider(container);
        }

        protected void Session_Start(object sender, EventArgs e)
        {

        }

        protected void Application_BeginRequest(object sender, EventArgs e)
        {

        }

        protected void Application_AuthenticateRequest(object sender, EventArgs e)
        {

        }

        protected void Application_Error(object sender, EventArgs e)
        {
            var exception = Server.GetLastError()?.GetBaseException();

            if (exception == null) return;

            Server.ClearError();

            try
            {
                ExceptionLogHelper.ExceptionHelper(exception);
            }
            catch (Exception ex)
            {
                string folderPath = Server.MapPath("~/Errors");

                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                string fileName = $"{DateTime.Now:yyyy-MM-dd_HH-mm-ss-fff}.txt";
                string filePath = Path.Combine(folderPath, fileName);

                string exceptionDetails = $@"Date: {DateTime.Now:yyyy-MM-dd_HH-mm-ss-fff}
                                         Exception Type: {ex.GetType().Name}
                                         Message: {ex.Message}
                                         StackTrace: {ex.StackTrace}";

                File.WriteAllText(filePath, exceptionDetails);
            }

            Response.Redirect("/Error.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }

        protected void Session_End(object sender, EventArgs e)
        {

        }

        protected void Application_End(object sender, EventArgs e)
        {
            //Container?.Dispose();
        }
    }
}