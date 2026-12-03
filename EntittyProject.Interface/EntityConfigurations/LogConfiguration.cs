using EntityProject.Domain.Entities;
using System.Data.Entity.ModelConfiguration;
using System.Xml.Schema;

namespace EntityProject.Persistence.EntityConfigurations;

public class LogConfiguration : EntityTypeConfiguration<ExceptionLog>
{
    public LogConfiguration()
    {
        ToTable("Logs");

        HasKey(l => l.Id);

        Property(l => l.ExceptionType);
        Property(l => l.UserId);
        Property(l => l.Message);
        Property(l => l.StackTrace);
        Property(l => l.CreatedAt);
    }
}
