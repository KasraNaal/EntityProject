using EntityProject.Domain.Entities;
using System.Linq;

namespace EntityProject.Application.ProductManagment;

public interface ISearchProduct
{
    IQueryable<Product> Respond(Request request = null);

    class Request
    {
        public int? Id { get; set; }
        public string KeyWord { get; set; }

    }
}

