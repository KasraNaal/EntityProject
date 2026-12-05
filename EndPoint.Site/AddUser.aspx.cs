using EndPoint.Site.Extensions;
using EntityProject.Application.Exceptions;
using EntityProject.Application.UserManagment;
using EntityProject.Domain.Entities;
using EntityProject.Persistence.DataBase_Frist;
using System;

namespace EndPoint.Site
{
    public partial class AddUser : BasePage
    {
        public IUserRegisterService userRegisterService { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnSubmitUser_Click(object sender, EventArgs e)
        {
            TryCatchException(() =>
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
            }, 
            lblMessege
            );

        }

        protected void Back_Click(object sender, EventArgs e)
        {
            Response.Redirect("Default.aspx");
        }
    }
}