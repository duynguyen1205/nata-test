using Microsoft.EntityFrameworkCore.Metadata.Internal;
using StoreManagement.REPOSITORY.Abstractions;

namespace StoreManagement.REPOSITORY.Entity;

public class MaterialReceipts : BaseEntity<Guid>, IAuditableEntity
{
    public string ReceiptNo { get; set; }
    public DateTimeOffset ReceiptDate { get; set; }
    public Guid ForestRegionId { get; set; }
    public ForestRegions ForestRegion { get; set; }
    public Guid CreatedByUserId { get; set; }
    public User User { get; set; }


    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdateAt { get; set; }
}