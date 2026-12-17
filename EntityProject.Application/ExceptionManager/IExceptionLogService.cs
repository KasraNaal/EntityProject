using EntityProject.Domain.Entities;
using System.Collections.Generic;

namespace EntityProject.Application.UserManagment;

public interface IExceptionLogService
{
    void LogException(Log exceptionLog);
    List<Log> GetAllLogs();
    int SyncLogToDatabase();
    string LogFolderPath { get; }
}
