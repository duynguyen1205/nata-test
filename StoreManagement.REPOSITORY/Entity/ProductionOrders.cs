using StoreManagement.REPOSITORY.Abstractions;
using StoreManagement.REPOSITORY.Enum;

namespace StoreManagement.REPOSITORY.Entity;

public class ProductionOrders : BaseEntity<Guid>, IAuditableEntity
{
    public string OrderNo { get; set; }
    public DateTimeOffset OrderDate { get; set; }
    public Guid MaterialTypeId { get; set; }
    public MaterialTypes MaterialType { get; set; }
    public decimal MaterialQuantityUsed { get; set; }
    public Guid ProductTypeId { get; set; }
    public ProductTypes ProductType { get; set; }
    public decimal ProductQuantityCreated { get; set; }
    public Status Status { get; set; }
    public Guid CreatedByUserId { get; set; }
    public User CreatedByUser { get; set; }
    public string Notes { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdateAt { get; set; }
}