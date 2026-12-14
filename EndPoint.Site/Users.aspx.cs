using EndPoint.Site.Helper;
using EntityProject.Application.UserManagment;
using System;
using System.Linq;
using System.Web.UI.WebControls;

namespace EndPoint.Site
{
    public partial class Users : BasePage
    {
        public ISearchUsers searchUsers { get; set; }
        public IDeleteUser deleteUser { get; set; }
        public IExceptionLogService exceptionLogServive { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadUsers();

            int unloggedException = exceptionLogService.GetAllLogs().Count();
            Toast.Info(this, $"You have {unloggedException} unlogged exceptions!");
        }

        protected void dgvShowUsersRowCommand(object sender, GridViewCommandEventArgs e)
        {
            TryCatchException(() =>
            {
                if (e.CommandName == "DeleteUser")
                {
                    string[] ids = e.CommandArgument.ToString().Split(',');

                    int userId = Convert.ToInt32(ids[0]);

                    deleteUser.Delete(userId);

                    Toast.Success(this, "User deleted successfully");

                    LoadUsers();
                }

                else if (e.CommandName == "EditUser")
                {
                    int userId = Convert.ToInt32(e.CommandArgument);

                    Response.Redirect($"EditUser.aspx?id={userId}");
                }
            });
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            dgvShowUsers.PageIndex = 0;
            LoadUsers();
        }

        protected void dgvShowUsers_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            dgvShowUsers.PageIndex = e.NewPageIndex;
            LoadUsers();
        }

        protected void AddUser_Click(object sender, EventArgs e)
        {
            Response.Redirect("AddUser.aspx");
        }

        private void LoadUsers()
        {
            var query = searchUsers.Respond(new ISearchUsers.Request
            {
                Keyword = txtbSearchUserName.Text
            });

            int totalCount = query.Count();
            dgvShowUsers.VirtualItemCount = totalCount;

            if (dgvShowUsers.PageIndex > 0 && dgvShowUsers.PageIndex * dgvShowUsers.PageSize >= totalCount)
                dgvShowUsers.PageIndex--;

            var result = query
                .OrderBy(u => u.Id)
                .Skip(dgvShowUsers.PageIndex * dgvShowUsers.PageSize)
                .Take(dgvShowUsers.PageSize)
                .Select(u => new ShowUserDto
                {
                    Id = u.Id,
                    FirstName = u.Person.FirstName,
                    LastName = u.Person.LastName,
                    UserName = u.UserName
                }).ToList();

            dgvShowUsers.DataSource = result;
            dgvShowUsers.DataBind();
        }

        protected void btnLogOut_Click(object sender, EventArgs e)
        {
            Session["Message"] = "Logged out!";
            Response.Redirect("Login.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }

        protected void btnLog_Click(object sender, EventArgs e)
        {
            Response.Redirect("ExceptionLog.aspx");
        }

        protected void btnTryToLog_Click(object sender, EventArgs e)
        {
            int reLoggedFile = exceptionLogService.ReLog();

            Toast.Success(this, $"{reLoggedFile} file(s) have been logged in database!");
        }
    }
}