using EntityProject.Domain.Interfaces;
using System;

namespace EntityProject.Domain.Entities;

public class Log : IEntity
{
    public int Id { get; set; }
    public string ExceptionType { get; set; }
    public string Message { get; set; }
    public string StackTrace { get; set; }
    public DateTime CreatedAt { get; set; }

    public Log()
    {
        
    }

    public Log(string exceptionType, string message, string stackTrace, DateTime? createAt = null)
    {
        ExceptionType = exceptionType;
        Message = message;
        StackTrace = stackTrace;
        CreatedAt = createAt ?? DateTime.Now;
    }
}
