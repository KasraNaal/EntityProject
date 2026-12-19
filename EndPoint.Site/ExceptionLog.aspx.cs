using EntityProject.Application.UserManagment;
using System;
using System.Web.UI.WebControls;
using static EndPoint.Site.Redirection.Glossary;

namespace EndPoint.Site
{
    public partial class ExceptionLog : BasePage
    {
        public IExceptionLogDataAccess exceptionLogDataAccess { get; set; }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadLogs();

        }

        protected void dgvShowExceptionLog_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            dgvShowExceptionLog.PageIndex = e.NewPageIndex;
            LoadLogs();
        }

        private void LoadLogs()
        {
            dgvShowExceptionLog.DataSource = exceptionLogDataAccess.GetAll();
            dgvShowExceptionLog.DataBind();
        }

        protected void dgvShowExceptionLog_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            RedirectTo(User().Url);
        }
    }
}