using EntityProject.Domain.Entities;
using System;
using System.Collections.Generic;

namespace EntityProject.Application.UserManagment;

public interface IExceptionLogService
{
    void LogException(Log exceptionLog);
    void LogException(Exception exception);
    List<Log> GetAllLogs();
    int SyncLogToDatabase();
    string LogFolderPath { get; }
}
