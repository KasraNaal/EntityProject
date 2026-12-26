using EntityProject.Domain.Interfaces;

namespace EntityProject.Domain.Entities;

public class Product : IEntity
{
    public int Id { get; set; }
    public Order order { get; set; }
    public string Name { get; set; }
    public int Inventory { get; set; }
    public string Description { get; set; }
    public string Category { get; set; }
}
