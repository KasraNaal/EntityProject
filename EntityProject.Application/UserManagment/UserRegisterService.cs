using EntityProject.Application.Exceptions;
using EntityProject.Application.Interface;
using EntityProject.Domain.Entities;
using FluentValidation;
using System.Linq;

namespace EntityProject.Application.UserManagment;

public sealed class UserRegisterService(IUserDataAccess userDataAccess, IDb db, IIsUserExist userExist, IValidator<User> createUsernValidator, IValidator<Person> createPersonValidator) : IUserRegisterService
{
    public string RegisterUser(UserRegisterRequest user)
    {
        var newPerson = new Person
        {
            FirstName = user.FirstName,
            LastName = user.LastName
        };

        var personValidation = createPersonValidator.Validate(newPerson);

        if (!personValidation.IsValid)
            throw new AppException(personValidation.Errors.First().ErrorMessage);


        var newUser = new User
        {
            UserName = user.UserName,
            Password = user.Password,
            Person = newPerson
        };

        var userValidation = createUsernValidator.Validate(newUser);

        if (!userValidation.IsValid)
            throw new AppException(userValidation.Errors.First().ErrorMessage);

        if (userExist.IsUserExist(user.UserName))
            throw new AppException("User already exist!");

        userDataAccess.Add(newUser);
        db.SaveChanges();

        return "User registered successfully";
    }
}