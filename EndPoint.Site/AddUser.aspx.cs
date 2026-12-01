using EndPoint.Site.Extensions;
using EntityProject.Application.Exceptions;
using EntityProject.Application.UserManagment;
using System;

namespace EndPoint.Site
{
    public partial class AddUser : System.Web.UI.Page
    {
        public IUserRegisterService userRegisterService { get; set; }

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
            catch (Exception)
            {
                lblMessege.ShowError("An unexpected error occurred!");
            }
        }

        protected void Back_Click(object sender, EventArgs e)
        {
            Response.Redirect("Default.aspx");
        }
    }
}