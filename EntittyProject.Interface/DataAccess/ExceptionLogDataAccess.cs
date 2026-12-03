using EntityProject.Application.Interface;
using EntityProject.Application.UserManagment;
using EntityProject.Domain.Entities;

namespace EntityProject.Persistence.DataAccess;

public class ExceptionLogDataAccess(IDb db) : IExceptionLogDataAccess
{
    public void Create(ExceptionLog exceptionLog)
    {
        db.Add(exceptionLog);

        db.SaveChanges();
    }
}
