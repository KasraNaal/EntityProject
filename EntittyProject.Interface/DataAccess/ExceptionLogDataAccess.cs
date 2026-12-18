using EntityProject.Application.Interface;
using EntityProject.Application.UserManagment;
using EntityProject.Domain.Entities;
using System.Collections.Generic;
using System.Linq;

namespace EntityProject.Persistence.DataAccess;

public sealed class ExceptionLogDataAccess(IDb db) : IExceptionLogDataAccess
{
    public void Create(Log exceptionLog)
    {
        db.Add(exceptionLog);

        db.SaveChanges();
    }

    public List<Log> GetAll()
    {
        return db.Query<Log>()
            .OrderByDescending(i => i.CreatedAt)
            .ToList();
    }
}
