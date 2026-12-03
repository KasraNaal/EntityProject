using EndPoint.Site.Extensions;
using EntityProject.Application.Exceptions;
using EntityProject.Application.PersonManagment;
using EntityProject.Application.UserManagment;
using EntityProject.Domain.Entities;
using System;
using static EntityProject.Application.UserManagment.IUpdateUser;

namespace EndPoint.Site
{
    public partial class EditUser : System.Web.UI.Page
    {
        public IGetUserById getUserById { get; set; }
        public IUpdateUser updateUser { get; set; }
        public IPersonDataAccess personDataAccess { get; set; }
        public IExceptionLogService exceptionLogService { get; set; }
        public IExceptionLogDataAccess exceptionLogDataAccess { get; set; }
        private int _userId => Request.QueryString.GetId();

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (IsPostBack)
                    return;

                var user = getUserById.Execute(_userId);

                if (user == null)
                {
                    Response.Redirect("Default.aspx");
                }
                else
                {
                    var person = personDataAccess.GetById(user.PersonId);

                    txtbFirstName.Text = person.FirstName;
                    txtbLastName.Text = person.LastName;
                    txtbUserName.Text = user.UserName;
                    txtbPassword.Attributes["value"] = user.Password;
                }
            }
            catch (AppException ex)
            {
                lblMessege.ShowError(ex.Message);
            }
            catch (Exception ex)
            {
                lblMessege.ShowError("Unexpected error happend. Please try again later!");

                exceptionLogService.LogException(new ExceptionLog
                {
                    ExceptionType = (ex.InnerException ?? ex).GetType().Name,
                    Message = ex.Message,
                    StackTrace = ex.StackTrace,
                    CreatedAt = DateTime.Now
                });
            }
        }

        protected void btnSubmitUser_Click(object sender, EventArgs e)
        {
            try
            {
                UpdateRequest updateRequest = new UpdateRequest
                {
                    Id = Convert.ToInt32(_userId),
                    FirstName = txtbFirstName.Text,
                    LastName = txtbLastName.Text,
                    UserName = txtbUserName.Text,
                    Password = txtbPassword.Text
                };

                updateUser.Update(updateRequest);
                Response.Redirect("Default.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (AppException ex)
            {
                lblMessege.ShowError(ex.Message);
            }
            catch (Exception)
            {
                lblMessege.ShowError("Unexpected error happend. Please try again later!");
            }
        }

        protected void Back_Click(object sender, EventArgs e)
        {
            Response.Redirect("Default.aspx");
        }
    }
}