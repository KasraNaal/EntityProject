namespace EntityProject.Persistence.DataAccess;

public class ProductDataAccess(IDb db) : IProductDataAccess
{
    public void Add(Product product)
    {
        db.Add(product);
    }
}