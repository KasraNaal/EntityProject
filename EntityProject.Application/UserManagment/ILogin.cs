using EntityProject.Domain.Entities;

namespace EntityProject.Application.UserManagment;

public interface ILogin
{
    public User Login(Request request);

    public class Request
    {
        public string UserName { get; set; }
        public string Password { get; set; }
    }
}
