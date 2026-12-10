using EntityProject.Application.UserManagment;
using System;
using EndPoint.Site.Helper;

namespace EndPoint.Site
{
    public partial class AddUser : BasePage
    {
        public IUserRegisterService userRegisterService { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Message"] is not null)
            {
                string message = Session["Message"].ToString();
                Session.Remove("Message");
                Toast.Success(this, message);
            }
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

                Toast.Success(this, "User added successfully");
            });
        }

        protected void Back_Click(object sender, EventArgs e)
        {
            Response.Redirect("Default.aspx");
        }
    }
}