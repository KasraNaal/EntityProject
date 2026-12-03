using EntityProject.Domain.Interfaces;
using System;

namespace EntityProject.Domain.Entities;

public class ExceptionLog : IEntity
{
    public int Id { get; set; }
    public string UserId { get; set; }
    public string ExceptionType { get; set; }
    public string Message { get; set; }
    public string StackTrace { get; set; }
    public DateTime CreatedAt { get; set; }
}
