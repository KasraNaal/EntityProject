using EntityProject.Application.Exceptions;
using EntityProject.Domain.Entities;

namespace EntityProject.Application.UserManagment;

public sealed class Login(IUserDataAccess userDataAccess) : ILogin
{
    User ILogin.Login(ILogin.Request request)
    {
        if (request is null)
            throw new AppException("Request cannot be null");


        User user = userDataAccess.GetByUserName(request.UserName);

        if (user is null || user.Password != request.Password)
            throw new AppException("Incorrect UserName or Password!");

        return user;
    }
}
