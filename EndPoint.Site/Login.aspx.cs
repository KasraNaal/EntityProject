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
        protected void Page_Load(object sender, EventArgs e)
        {
            
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string userName = txtbUserName.Text;
            string password = txtbPassword.Text;
            try
            {
                User user = login.Login(new ILogin.Request
                {
                    UserName = userName,
                    Password = password
                });

                Response.Redirect("Default.aspx");
            }
            catch(AppException ex)
            {
                lblMessage.ShowError(ex.Message);
            }
            catch (Exception)
            {
                lblMessage.ShowError("An unexpected error occurred. Please try again later.");
            }
        }
        }
    }
}