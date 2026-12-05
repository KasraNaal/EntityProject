using EntityProject.Domain.Entities;
using System.Collections.Generic;

namespace EntityProject.Application.UserManagment;

public interface IExceptionLogDataAccess
{
    void Create(Log exceptionLog);
    List<Log> GetAll();
}
