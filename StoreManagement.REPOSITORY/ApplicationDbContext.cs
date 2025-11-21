using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using StoreManagement.REPOSITORY.Entity;
using StoreManagement.REPOSITORY.Interceptions;

namespace StoreManagement.REPOSITORY;

public class ApplicationDbContext : DbContext
{
    private readonly IConfiguration _configuration;

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, IConfiguration configuration)
        : base(options)
    {
        _configuration = configuration;
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<ForestRegions> ForestRegions { get; set; }
    public DbSet<MaterialReceiptLines> MaterialReceiptLines { get; set; }
    public DbSet<MaterialReceipts> MaterialReceipts { get; set; }
    public DbSet<MaterialTypes> MaterialTypes { get; set; }
    public DbSet<ProductTypes> ProductTypes { get; set; }
    public DbSet<ProductionOrders> ProductionOrders { get; set; }


    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (_configuration == null)
        {
            throw new Exception("❌ IConfiguration is not injected into ApplicationDbContext.");
        }

        var connectionString = _configuration["ConnectionStrings:DefaultConnectionString"];
        if (string.IsNullOrEmpty(connectionString))
        {
            throw new Exception("❌ Connection string is missing! Ensure it is set in .env or appsettings.json.");
        }

        optionsBuilder.UseSqlServer(connectionString);
        optionsBuilder.AddInterceptors(new UpdateAuditableInterceptor());
        optionsBuilder.AddInterceptors(new DeleteAuditableInterceptor());
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        foreach (var relationship in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
        {
            relationship.DeleteBehavior = DeleteBehavior.NoAction;
        }

        modelBuilder.Entity<MaterialReceiptLines>(entity => { entity.Property(e => e.Quantity).HasPrecision(18, 3); });

        modelBuilder.Entity<ProductionOrders>(entity =>
        {
            entity.Property(e => e.MaterialQuantityUsed).HasPrecision(18, 3);
            entity.Property(e => e.ProductQuantityCreated).HasPrecision(18, 3);
        });
        const string password = "ImYcGwIRCkB0F6G84jfmpQ==:VMj8H35k5MbA6LSyP8coXHKcF2q4SNcdJkWLCME/8AA=";
        var roles = new List<Role>
        {
            new()
            {
                Id = Guid.Parse("00000000-0000-0000-0000-000000000011"),
                Name = "Admin",
                Description = "Administrator role",
                CreatedAt = DateTimeOffset.UtcNow,
                UpdateAt = DateTimeOffset.UtcNow
            },
            new()
            {
                Id = Guid.Parse("00000000-0000-0000-0000-000000000012"),
                Name = "User",
                Description = "Standard user role",
                CreatedAt = DateTimeOffset.UtcNow,
                UpdateAt = DateTimeOffset.UtcNow
            }
        };

        modelBuilder.Entity<Role>().HasData(roles);

        var users = new List<User>
        {
            new User
            {
                Id = Guid.NewGuid(),
                UserName = "admin",
                PasswordHash = password,
                FullName = "Quản trị viên",
                RoleId = roles[0].Id, // hoặc Guid nếu RoleId là GUID
                IsActive = true,
                CreatedAt = DateTimeOffset.UtcNow,
                UpdateAt = DateTimeOffset.UtcNow
            },
            new User
            {
                Id = Guid.NewGuid(),
                UserName = "user1",
                PasswordHash = password,
                FullName = "Nhân viên kho",
                RoleId = roles[1].Id,
                IsActive = true,
                CreatedAt = DateTimeOffset.UtcNow,
                UpdateAt = DateTimeOffset.UtcNow
            }
        };
        modelBuilder.Entity<User>().HasData(users);
    }
}