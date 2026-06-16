using Microsoft.EntityFrameworkCore;
using PerfumeShop.Domain.Entities;

namespace PerfumeShop.Infrastructure.Persistence;

public sealed class PerfumeShopDbContext(DbContextOptions<PerfumeShopDbContext> options) : DbContext(options)
{
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Brand> Brands => Set<Brand>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Perfume> Perfumes => Set<Perfume>();
    public DbSet<PerfumeImageCache> PerfumeImageCaches => Set<PerfumeImageCache>();
    public DbSet<Comment> Comments => Set<Comment>();
    public DbSet<Rating> Ratings => Set<Rating>();
    public DbSet<Favorite> Favorites => Set<Favorite>();
    public DbSet<Cart> Carts => Set<Cart>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Role>(entity =>
        {
            entity.Property(x => x.Name).HasMaxLength(30).IsRequired();
            entity.HasIndex(x => x.Name).IsUnique();
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(x => x.FirstName).HasMaxLength(50).IsRequired();
            entity.Property(x => x.LastName).HasMaxLength(50).IsRequired();
            entity.Property(x => x.Email).HasMaxLength(150).IsRequired();
            entity.Property(x => x.PasswordHash).HasMaxLength(500).IsRequired();
            entity.Property(x => x.PhoneNumber).HasMaxLength(30).IsRequired();
            entity.Property(x => x.Address).HasMaxLength(250).IsRequired();
            entity.HasIndex(x => x.Email).IsUnique();
            entity.HasOne(x => x.Cart)
                .WithOne(x => x.User)
                .HasForeignKey<Cart>(x => x.UserId);
        });

        modelBuilder.Entity<Brand>(entity =>
        {
            entity.Property(x => x.Name).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Description).HasMaxLength(600).IsRequired();
            entity.Property(x => x.LogoUrl).HasMaxLength(500).IsRequired();
            entity.HasIndex(x => x.Name).IsUnique();
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.Property(x => x.Name).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Description).HasMaxLength(400).IsRequired();
            entity.HasIndex(x => x.Name).IsUnique();
        });

        modelBuilder.Entity<Perfume>(entity =>
        {
            entity.Property(x => x.Name).HasMaxLength(120).IsRequired();
            entity.Property(x => x.Description).HasMaxLength(2000).IsRequired();
            entity.Property(x => x.ImageUrl).HasMaxLength(500).IsRequired();
            entity.Property(x => x.ThumbnailUrl).HasMaxLength(500).IsRequired();
            entity.Property(x => x.VerifiedImageUrl).HasMaxLength(500).IsRequired();
            entity.Property(x => x.TopNotes).HasMaxLength(500).IsRequired();
            entity.Property(x => x.MiddleNotes).HasMaxLength(500).IsRequired();
            entity.Property(x => x.BaseNotes).HasMaxLength(500).IsRequired();
            entity.Property(x => x.Seasons).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Longevity).HasMaxLength(80).IsRequired();
            entity.Property(x => x.Sillage).HasMaxLength(80).IsRequired();
            entity.Property(x => x.Occasion).HasMaxLength(120).IsRequired();
            entity.Property(x => x.Price).HasPrecision(18, 2);
        });

        modelBuilder.Entity<PerfumeImageCache>(entity =>
        {
            entity.Property(x => x.Brand).HasMaxLength(120).IsRequired();
            entity.Property(x => x.PerfumeName).HasMaxLength(160).IsRequired();
            entity.Property(x => x.ImageUrl).HasMaxLength(500).IsRequired();
            entity.Property(x => x.ThumbnailUrl).HasMaxLength(500).IsRequired();
            entity.Property(x => x.VerifiedImageUrl).HasMaxLength(500).IsRequired();
            entity.Property(x => x.Source).HasMaxLength(250).IsRequired();
            entity.HasIndex(x => new { x.Brand, x.PerfumeName }).IsUnique();
        });

        modelBuilder.Entity<Comment>(entity =>
        {
            entity.Property(x => x.Text).HasMaxLength(1000).IsRequired();
        });

        modelBuilder.Entity<Rating>(entity =>
        {
            entity.HasIndex(x => new { x.UserId, x.PerfumeId }).IsUnique();
        });

        modelBuilder.Entity<Favorite>(entity =>
        {
            entity.HasIndex(x => new { x.UserId, x.PerfumeId }).IsUnique();
        });

        modelBuilder.Entity<CartItem>(entity =>
        {
            entity.HasIndex(x => new { x.CartId, x.PerfumeId }).IsUnique();
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.Property(x => x.TotalPrice).HasPrecision(18, 2);
            entity.Property(x => x.RecipientName).HasMaxLength(120).IsRequired();
            entity.Property(x => x.RecipientPhone).HasMaxLength(30).IsRequired();
            entity.Property(x => x.DeliveryAddress).HasMaxLength(250).IsRequired();
            entity.Property(x => x.PaymentMethod).HasMaxLength(40).IsRequired();
            entity.Property(x => x.PaymentCardLabel).HasMaxLength(80).IsRequired();
            entity.Property(x => x.Notes).HasMaxLength(500).IsRequired();
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.Property(x => x.Price).HasPrecision(18, 2);
        });

        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.Property(x => x.Token).HasMaxLength(200).IsRequired();
            entity.HasIndex(x => x.Token).IsUnique();
        });
    }
}
