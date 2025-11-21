using StoreManagement.REPOSITORY.Abstractions;

namespace StoreManagement.REPOSITORY.Entity;

public class MaterialReceiptLines : BaseEntity<Guid>, IAuditableEntity
{
    public Guid MaterialReceiptId { get; set; }
    public MaterialReceipts MaterialReceipts { get; set; }
    public Guid MaterialTypeId { get; set; }
    public MaterialTypes MaterialType { get; set; }
    public decimal Quantity { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdateAt { get; set; }
}