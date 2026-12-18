using EndPoint.Site.Navigation;
using EndPoint.Site.ToastNotification;
using EntityProject.Application.Exceptions;
using EntityProject.Application.UserManagment;
using EntityProject.Domain.Entities;
using System;
using System.IO;
using System.Linq;

namespace EndPoint.Site
{
    public partial class Login : BasePage
    {
        public ILogin login { get; set; }
        public IExceptionLogService exceptionLogServices { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                string userName = txtbUserName.Text;
                string password = txtbPassword.Text;

                User user = login.Login(new ILogin.Request
                {
                    UserName = userName,
                    Password = password
                });

                string path = exceptionLogServices.LogFolderPath;
                int unloggedException = (Directory.GetFiles(path, "*.txt")).Count();

                Session["Message"] = "Login successfull!";
                Session["UnloggedExceptions"] = unloggedException;

                //Response.Redirect("Users.aspx", false);
                NavigateTo(AppPages.Users());
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (AppException ex)
            {
                Toast.Error(this, $"{ex.Message}");
            }
            catch (Exception ex)
            {
                Toast.Error(this, "An unexpected error occurred. Please try again later!");

                exceptionLogService.LogException(new Log
                {
                    ExceptionType = (ex.InnerException ?? ex).GetType().Name,
                    Message = ex.Message,
                    StackTrace = ex.StackTrace,
                    CreatedAt = DateTime.Now
                });
            }
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            //Response.Redirect("AddUser.aspx");
            NavigateTo(AppPages.AddUser());
        }
    }
}