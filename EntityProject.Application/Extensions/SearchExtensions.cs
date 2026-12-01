using EntityProject.Domain.Interfaces;
using System.Linq;

namespace EntityProject.Application.Extensions;

public static class SearchExtensions
{
    public static IQueryable<TEntity> FilterById<TEntity>(this IQueryable<TEntity> items, int? id) where TEntity : class, IEntity
    {
        return id is null ? items : items.Where(i => i.Id == id.Value);
    }
}
