using EntityProject.Domain.Entities;
using System.Data.Entity.ModelConfiguration;

namespace EntityProject.Persistence.EntityConfigurations;

public class LogConfiguration : EntityTypeConfiguration<Log>
{
    public LogConfiguration()
    {
        ToTable("Logs");

        HasKey(l => l.Id);

        Property(l => l.ExceptionType);
        Property(l => l.Message);
        Property(l => l.StackTrace);
        Property(l => l.CreatedAt);
    }
}
