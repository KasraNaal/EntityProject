using EntityProject.Domain.Entities;
using System.Data.Entity.ModelConfiguration;

namespace EntityProject.Persistence.EntityConfigurations;

public class PersonConfiguration : EntityTypeConfiguration<Person>
{
    public PersonConfiguration()
    {
        ToTable("People");

        HasKey(p => p.Id);

        Property(p => p.FirstName).IsRequired().HasMaxLength(50);
        Property(p => p.LastName).IsRequired().HasMaxLength(50);
    }
}
