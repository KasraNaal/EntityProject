using EntityProject.Domain.Entities;

namespace EntityProject.Application.UserManagment;

public interface IExceptionLogService
{
    void LogException(Log exceptionLog);
}
