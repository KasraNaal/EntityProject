namespace EntityProject.Application.ProductManagment;

public interface IProductRegisterService
{
    public class Request
    {
        public string Name { get; set; }
        public int Inventory { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
    }
}
