namespace EndPoint.Site.Redirection;

public static class Glossary
{
    public static PageInfoModel Login() => new PageInfoModel("Login Page", "./Login.aspx");
    public static PageInfoModel AddUser() => new PageInfoModel("Add User Page", "./AddUser.aspx");
    public static PageInfoModel EditUser(int userId) => new PageInfoModel("Edit User Page", "./EditUser.aspx");
    public static PageInfoModel ExceptionLog() => new PageInfoModel("Show Exception Log Page", "./ExceptionLog.aspx");
    public static PageInfoModel User() => new PageInfoModel("User Page", "./Users.aspx");
}