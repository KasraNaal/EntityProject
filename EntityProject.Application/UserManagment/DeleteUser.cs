using EntityProject.Application.Exceptions;
using EntityProject.Application.Extensions;
using EntityProject.Application.Interface;
using EntityProject.Application.PersonManagment;
using System;

namespace EntityProject.Application.UserManagment;

public class Delete(
    IUserDataAccess userDataAccess,
    IDb db,
    IPersonDataAccess personDataAccess) : IDeleteUser
{
    void IDeleteUser.Delete(int userId)
    {
        if (userId.IsNegetiveOrZero())
            throw new AppException("Invalid userId!");


        var user = userDataAccess.GetForUpdate(userId);

        if (user is null)
            throw new AppException("User not found!");

        userDataAccess.Delete(user);


        var person = personDataAccess.GetForUpdate(user.PersonId);

        if (person is null)
            throw new AppException("Person not found!");

        personDataAccess.Delete(person);

        db.SaveChanges();
    }
}