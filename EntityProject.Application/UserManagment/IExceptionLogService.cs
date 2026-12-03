using EntityProject.Domain.Entities;
using System;

namespace EntityProject.Application.UserManagment;

public interface IExceptionLogService
{
    void LogException(ExceptionLog exceptionLog);
}
