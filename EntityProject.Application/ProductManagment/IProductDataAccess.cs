using EntityProject.Domain.Entities;
using System.Collections.Generic;

namespace EntityProject.Application.ProductManagment;

public interface IProductDataAccess
{
    void Add(Product product);
    List<Product> GetAll();
    void Delete(Product product);
    Product GetForUpdate(int productId);
    Product GetById(int productId);
    Product GetByProductName(string productName);
}
