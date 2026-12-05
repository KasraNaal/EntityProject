using EntityProject.Application.UserManagment;
using EntityProject.Persistence.DataAccess;
using System;
using System.Web.UI.WebControls;


namespace EndPoint.Site
{
    public partial class ExceptionLog : System.Web.UI.Page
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
            Response.Redirect("Default.aspx");
        }
    }
}