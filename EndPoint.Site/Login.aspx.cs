using EntityProject.Application.Interface;
using EntityProject.Application.UserManagment;
using System;
using EntityProject.Domain.Entities;
using EntityProject.Application.Exceptions;
using EndPoint.Site.Extensions;

namespace EndPoint.Site
{
    public partial class Login : System.Web.UI.Page
    {
        public ILogin login { get; set; }
        public IExceptionLogService exceptionLogService { get; set; }
        public IExceptionLogDataAccess exceptionLogDataAccess { get; set; }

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

                Response.Redirect("Default.aspx");
            }
            catch (AppException ex)
            {
                lblMessage.ShowError(ex.Message);
            }
            catch (Exception ex)
            {
                lblMessage.ShowError("An unexpected error occurred. Please try again later.");

                exceptionLogService.LogException(new ExceptionLog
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
            Response.Redirect("AddUser.aspx");
        }
    }
}