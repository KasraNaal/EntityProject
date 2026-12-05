using EntityProject.Domain.Entities;
using System;
using System.Collections.Generic;

namespace EntityProject.Application.UserManagment;

public class ExceptionLogService(IExceptionLogDataAccess exceptionLogDataAccess) : IExceptionLogService
{
    public void LogException(Log exceptionLog)
    {
        var log = new Log
        {
            ExceptionType = exceptionLog.ExceptionType,
            Message = exceptionLog.Message,
            StackTrace = exceptionLog.StackTrace,
            CreatedAt = DateTime.UtcNow
        };

        exceptionLogDataAccess.Create(log);
    }

    public List<Log> GetAllLogs()
    {
        return exceptionLogDataAccess.GetAll();
    }
}
