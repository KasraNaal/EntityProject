using EntityProject.Domain.Entities;

namespace EntityProject.Application.UserManagment;

public interface IExceptionLogDataAccess
{
    void Create(ExceptionLog exceptionLog);
}
