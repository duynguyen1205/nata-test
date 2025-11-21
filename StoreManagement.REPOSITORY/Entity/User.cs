using StoreManagement.REPOSITORY.Abstractions;

namespace StoreManagement.REPOSITORY.Entity;

public class User : BaseEntity<Guid>, IAuditableEntity
{
    public string UserName { get; set; }
    public string PasswordHash { get; set; }
    public string FullName { get; set; }
    public bool IsActive { get; set; }
    public Guid RoleId { get; set; }
    public Role Role { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdateAt { get; set; }
}