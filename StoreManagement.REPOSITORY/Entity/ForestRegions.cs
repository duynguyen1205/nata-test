using StoreManagement.REPOSITORY.Abstractions;

namespace StoreManagement.REPOSITORY.Entity;

public class ForestRegions : BaseEntity<Guid>, IAuditableEntity
{
    public string Name { get; set; }
    public string Address { get; set; }
    public string OwnerName { get; set; }
    public string? FSCCode { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdateAt { get; set; }
}