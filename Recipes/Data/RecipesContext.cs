
using Microsoft.EntityFrameworkCore;
using Recipes.Models;

namespace Recipes.Data;

public class RecipesContext : DbContext
{
    public RecipesContext(DbContextOptions<RecipesContext> options)
        : base(options) { }

    public DbSet<Recipe> Recipes => Set<Recipe>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Cuisine> Cuisines => Set<Cuisine>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Recipe>()
            .HasIndex(r => r.Name)
            .IsUnique();

        b.Entity<Recipe>()
            .HasOne(r => r.Category)
            .WithMany()
            .HasForeignKey(r => r.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        b.Entity<Recipe>()
            .HasOne(r => r.Cuisine)
            .WithMany()
            .HasForeignKey(r => r.CuisineId)
            .OnDelete(DeleteBehavior.Restrict);
            
        b.Entity<Category>()
            .HasIndex(c => c.Name)
            .IsUnique();

        b.Entity<Cuisine>()
            .HasIndex(c => c.Name)
            .IsUnique();
    }
}
