using EndPoint.Site.Extensions;
using EntityProject.Application.PersonManagment;
using EntityProject.Application.UserManagment;
using System;
using static EntityProject.Application.UserManagment.IUpdateUser;
using static EndPoint.Site.Redirection.Glossary;

namespace EndPoint.Site
{
    public partial class EditUser : BasePage
    {
        public IGetUserById getUserById { get; set; }
        public IUpdateUser updateUser { get; set; }
        public IPersonDataAccess personDataAccess { get; set; }
        private int _userId => Request.QueryString.GetId();

        protected void Page_Load(object sender, EventArgs e)
        {
            TryCatchException(() =>
            {
                if (IsPostBack)
                    return;

                var user = getUserById.Execute(_userId);

                if (user == null)
                {
                    Session["ErrorMessage"] = "User not found.";
                    //Response.Redirect("Users.aspx", false);
                    RedirectTo(User().Url);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }

                var person = personDataAccess.GetById(user.PersonId);

                txtbFirstName.Text = person.FirstName;
                txtbLastName.Text = person.LastName;
                txtbUserName.Text = user.UserName;
                txtbPassword.Text = user.Password;
            });
        }

        protected void btnSubmitUser_Click(object sender, EventArgs e)
        {
            TryCatchException(() =>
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
                Session["Message"] = "User updated successfully";
                //Response.Redirect("Users.aspx", false);
                RedirectTo(User().Url);
                Context.ApplicationInstance.CompleteRequest();
            });
        }

        protected void Back_Click(object sender, EventArgs e)
        {
            //Response.Redirect("Users.aspx");
            RedirectTo(User().Url);
        }
    }
}