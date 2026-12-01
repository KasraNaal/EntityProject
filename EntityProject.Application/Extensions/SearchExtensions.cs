using EntityProject.Application.PersonManagment;
using EntityProject.Application.UserManagment;
using EntityProject.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;

namespace EntityProject.Application.Extensions;

public static class SearchExtensions
{
    public static IQueryable<TEntity> FilterById<TEntity>(this IQueryable<TEntity> items, int? id) where TEntity : class, IEntity
    {
        return id is null ? items : items.Where(i => i.Id == id.Value);
    }
}
