using EndPoint.Site.Extensions;
using EntityProject.Application.Exceptions;
using EntityProject.Application.PersonManagment;
using EntityProject.Application.UserManagment;
using EntityProject.Domain.Entities;
using System;
using static EntityProject.Application.UserManagment.IUpdateUser;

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
            },
            lblMessege
            );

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
                Response.Redirect("Default.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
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