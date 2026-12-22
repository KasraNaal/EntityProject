using EntityProject.Domain.Entities;
using System.Collections.Generic;

namespace EntityProject.Application.ProductManagment;

public interface IProductDataAccess
{
    void Add(Product product);
    List<Product> GetAll();
    void Delete(int productId);
    void Update(Product product);
    void GetById(int productId);
}
