using System;

namespace EntityProject.Domain.Entities;

public class ExceptionLog
{
    public int Id { get; set; }
    public string Exception { get; set; }
    public string Message { get; set; }
    public string StackTrace { get; set; }
    public DateTime CreatedAt { get; set; }
}
