namespace EndPoint.Site.Navigation;

public static class AppPages
{
    public static PageInfoModel Login() => new PageInfoModel("~/Login.aspx", "Login to system");
    public static PageInfoModel AddUser() => new PageInfoModel("~/AddUser.aspx", "Add user page");
    public static PageInfoModel Users(string search = null) => new PageInfoModel("~/Users.aspx", "Users page").WithParam("q", search);
    public static PageInfoModel EditUser(int userId) => new PageInfoModel("~/EditUser.aspx", "Edit user").WithParam("id", userId);
    public static PageInfoModel Error(string code = "500") => new PageInfoModel("~/Error.aspx", "Error").WithParam("code", code);
    public static PageInfoModel ExceptionLog() => new PageInfoModel("~/ExceptionLog.aspx", "Exception log page");
}