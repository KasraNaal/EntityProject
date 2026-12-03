using EntityProject.Domain.Entities;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;

namespace EntityProject.Persistence.EntityConfigurations;

public class UserConfiguration : EntityTypeConfiguration<User>
{
    public UserConfiguration()
    {
        HasKey(u => u.Id);

        HasRequired(u => u.Person).WithMany().HasForeignKey(u => u.PersonId).WillCascadeOnDelete(true);

        Property(u => u.PersonId).HasColumnAnnotation(
            IndexAnnotation.AnnotationName,
            new IndexAnnotation(
                new IndexAttribute("IX_User_PersonId")
                {
                    IsUnique = true
                }
            )
        );

        Property(u => u.UserName).IsRequired().HasMaxLength(50);

        Property(u => u.Password).IsRequired().HasMaxLength(50);
    }
}
