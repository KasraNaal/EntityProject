using EntityProject.Application.UserManagment;
using System;
using EndPoint.Site.ToastNotification;
using static EndPoint.Site.Redirection.Glossary;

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
            if (!Page.IsValid)
                return;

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

                Toast.Success(this, "User added successfully");
            });
        }

        protected void Back_Click(object sender, EventArgs e)
        {
            RedirectTo(User().Url);
        }
    }
}