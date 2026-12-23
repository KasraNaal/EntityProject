using EntityProject.Application.Interface;
using EntityProject.Application.ProductManagment;
using EntityProject.Domain.Entities;
using System.Collections.Generic;
using System.Linq;

namespace EntityProject.Persistence.DataAccess;

public class ProductDataAccess(IDb db, ISearchProduct searchProduct) : IProductDataAccess
{
    public void Add(Product product)
    {
        db.Add(product);
    }

    public void Delete(Product product)
    {
        db.Delete(product);
    }

    public List<Product> GetAll()
    {
        return db.Query<Product>()
            .OrderBy(p => p.Id)
            .ToList();
    }

    public Product GetById(int productId)
    {
        return searchProduct.Respond(new ISearchProduct.Request { Id = productId }).SingleOrDefault();
    }

    public Product GetForUpdate(int productId)
    {
        return searchProduct.Respond(new ISearchProduct.Request { Id = productId }).SingleOrDefault();
    }
    public Product GetByProductName(string productName)
    {
        return searchProduct.Respond(new ISearchProduct.Request
        {
            KeyWord = productName
        }).SingleOrDefault();
    }
}