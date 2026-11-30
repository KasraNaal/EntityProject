using EntityProject.Application.Exceptions;
using EntityProject.Application.Extensions;
using EntityProject.Domain.Entities;

namespace EntityProject.Application.UserManagment;

public class GetUserById(IUserDataAccess userDataAccess) : IGetUserById
{
    public User Execute(int id)
    {
        if(id.IsPositive())
            return userDataAccess.GetById(id);

        return null;        // then throw excption
    }
}