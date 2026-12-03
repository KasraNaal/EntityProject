using EndPoint.Site.Extensions;
using EntityProject.Application.Exceptions;
using EntityProject.Application.UserManagment;
using EntityProject.Domain.Entities;
using System;

namespace EndPoint.Site
{
    public partial class AddUser : System.Web.UI.Page
    {
        public IUserRegisterService userRegisterService { get; set; }
        public IExceptionLogService exceptionLogService { get; set; }
        public IExceptionLogDataAccess exceptionLogDataAccess { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnSubmitUser_Click(object sender, EventArgs e)
        {
            try
            {
                UserRegisterRequest user = new UserRegisterRequest
                {
                    FirstName = txtbFirstName.Text,
                    LastName = txtbLastName.Text,
                    UserName = txtbUserName.Text,
                    Password = txtbPassword.Text
                };

                var message = userRegisterService.RegisterUser(user);
                lblMessege.ShowError(message);
            }
            catch (AppException ex)
            {
                lblMessege.ShowError(ex.Message);
            }
            catch (Exception ex)
            {
                lblMessege.ShowError("An unexpected error occurred!");

                exceptionLogService.LogException(new ExceptionLog
                {
                    ExceptionType = (ex.InnerException ?? ex).GetType().Name,
                    Message = ex.Message,
                    StackTrace = ex.StackTrace,
                    CreatedAt = DateTime.Now
                });
            }
        }

        protected void Back_Click(object sender, EventArgs e)
        {
            Response.Redirect("Default.aspx");
        }
    }
}