using EntityProject.Domain.Interfaces;

namespace EntityProject.Domain.Entities;

public class Order : IEntity
{
    public int Id { get ; set ; }
    public int UserId { get; set; }
    public int ProductId { get; set; }
    public int Quantity {  get; set; }
    public string Address { get; set; }
    public bool IsPaid {  get; set; }
}
