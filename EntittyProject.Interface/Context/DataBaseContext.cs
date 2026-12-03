using EntityProject.Application.Interface;
using EntityProject.Domain.Entities;
using EntityProject.Persistence.EntityConfigurations;
using System.Data.Entity;
using System.Linq;

namespace EntityProject.Persistence.Context;

public class DataBaseContext : DbContext, IDb
{
    public DataBaseContext() : base("name=DataBaseContext")
    {
        Database.SetInitializer(new CreateDatabaseIfNotExists<DataBaseContext>());
    }

    public DbSet<User> Users { get; set; }


    TEntity IDb.Add<TEntity>(TEntity entity)
    {
        return base.Set<TEntity>().Add(entity);
    }

    void IDb.Delete<TEntity>(TEntity entity)
    {
        var entry = base.Entry(entity);

        if (entry.State == EntityState.Detached)
        {
            base.Set<TEntity>().Attach(entity);
        }

        base.Set<TEntity>().Remove(entity);
    }

    IQueryable<TEntity> IDb.Query<TEntity>()
    {
        return base.Set<TEntity>().AsNoTracking();
    }

    IQueryable<TEntity> IDb.Set<TEntity>()
    {
        return base.Set<TEntity>();
    }

    protected override void OnModelCreating(DbModelBuilder modelBuilder)
    {
        modelBuilder.Configurations.Add(new UserConfiguration());
        modelBuilder.Configurations.Add(new PersonConfiguration());
        modelBuilder.Configurations.Add(new LogConfiguration());

        base.OnModelCreating(modelBuilder);
    }

    int IDb.SaveChanges()
    {
        return base.SaveChanges();
    }
}
