using StoreManagement.REPOSITORY.Abstractions;

namespace StoreManagement.REPOSITORY.Entity;

public class Role : BaseEntity<Guid>, IAuditableEntity
{
    public string Name { get; set; }
    public string Description { get; set; }
    public ICollection<User> Users { get; set; } = new List<User>();
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdateAt { get; set; }
}