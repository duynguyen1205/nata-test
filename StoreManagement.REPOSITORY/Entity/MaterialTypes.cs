using StoreManagement.REPOSITORY.Abstractions;

namespace StoreManagement.REPOSITORY.Entity;

public class MaterialTypes : BaseEntity<Guid>, IAuditableEntity
{
    public string Code { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string Unit { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdateAt { get; set; }
}