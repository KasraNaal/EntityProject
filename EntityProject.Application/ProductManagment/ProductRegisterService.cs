
using EntityProject.Application.Interface;
using EntityProject.Domain.Entities;
using static EntityProject.Application.ProductManagment.IProductRegisterService;

namespace EntityProject.Application.ProductManagment;

public class ProductRegisterService(IProductDataAccess productDataAccess, IDb db) : IProductRegisterService
{
    public bool RegisterProduct(Request product)
    {
        var newProduct = new Product
        {
            Name = product.Name,
            Inventory = product.Inventory,
            Description = product.Description,
            Category = product.Category
        };

        // validate new product

        productDataAccess.Add(newProduct);
        db.SaveChanges();

        return true;
    }
}
