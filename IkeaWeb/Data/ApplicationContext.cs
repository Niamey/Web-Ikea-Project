using IkeaWeb.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace IkeaWeb.Data;

public class ApplicationContext
    : IdentityDbContext<ApplicationUser>
{
    public ApplicationContext(
        DbContextOptions<ApplicationContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products { get; set; }

    public DbSet<Category> Categories { get; set; }

    public DbSet<Color> Colors { get; set; }

    public DbSet<Material> Materials { get; set; }

    public DbSet<Room> Rooms { get; set; }

    public DbSet<ProductImage> ProductImages { get; set; }

    public DbSet<ProductRoom> ProductRooms { get; set; }

    public DbSet<Collection> Collections { get; set; }

    public DbSet<CollectionProduct> CollectionProducts { get; set; }

    public DbSet<Article> Articles { get; set; }

    public DbSet<ArticleCategory> ArticleCategories { get; set; }

    public DbSet<Banner> Banners { get; set; }

    public DbSet<Store> Stores { get; set; }

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>()
            .HasIndex(p => p.ArticleNumber)
            .IsUnique();

        modelBuilder.Entity<Category>()
            .HasOne(c => c.Parent)
            .WithMany(c => c.Subcategories)
            .HasForeignKey(c => c.ParentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Product>()
            .HasOne(p => p.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Product>()
            .HasOne(p => p.Color)
            .WithMany(c => c.Products)
            .HasForeignKey(p => p.ColorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Product>()
            .HasOne(p => p.Material)
            .WithMany(m => m.Products)
            .HasForeignKey(p => p.MaterialId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ProductImage>()
            .HasOne(i => i.Product)
            .WithMany(p => p.Images)
            .HasForeignKey(i => i.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ProductRoom>()
            .HasKey(pr => new
            {
                pr.ProductId,
                pr.RoomId
            });

        modelBuilder.Entity<ProductRoom>()
            .HasOne(pr => pr.Product)
            .WithMany(p => p.ProductRooms)
            .HasForeignKey(pr => pr.ProductId);

        modelBuilder.Entity<ProductRoom>()
            .HasOne(pr => pr.Room)
            .WithMany(r => r.ProductRooms)
            .HasForeignKey(pr => pr.RoomId);

        modelBuilder.Entity<Collection>()
            .HasIndex(c => c.Slug)
            .IsUnique();

        modelBuilder.Entity<CollectionProduct>()
            .HasKey(cp => new
            {
                cp.CollectionId,
                cp.ProductId
            });

        modelBuilder.Entity<CollectionProduct>()
            .HasOne(cp => cp.Collection)
            .WithMany(c => c.CollectionProducts)
            .HasForeignKey(cp => cp.CollectionId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<CollectionProduct>()
            .HasOne(cp => cp.Product)
            .WithMany(p => p.CollectionProducts)
            .HasForeignKey(cp => cp.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ArticleCategory>()
            .HasIndex(c => c.Slug)
            .IsUnique();

        modelBuilder.Entity<Article>()
            .HasIndex(a => a.Slug)
            .IsUnique();

        modelBuilder.Entity<Article>()
            .HasOne(a => a.ArticleCategory)
            .WithMany(c => c.Articles)
            .HasForeignKey(a => a.ArticleCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Banner>()
            .HasIndex(b => b.Code)
            .IsUnique();

        modelBuilder.Entity<Store>()
            .HasIndex(s => s.Code)
            .IsUnique();
    }
}