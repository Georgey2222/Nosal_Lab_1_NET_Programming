using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Recipes.Data;
using Recipes.Models;
using Recipes.Services;
using Xunit;

namespace Recipes.Tests;

public class SummaryCalculatorTests : IDisposable
{
    private readonly SqliteConnection connection;
    private readonly RecipesContext db;

    public SummaryCalculatorTests()
    {
        connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();

        var options = new DbContextOptionsBuilder<RecipesContext>()
            .UseSqlite(connection)
            .Options;

        db = new RecipesContext(options);
        db.Database.EnsureCreated();
    }

    public void Dispose()
    {
        db.Dispose();
        connection.Dispose();
    }

    private Recipe CreateRecipe(
        string name,
        int cookingTime,
        Category category,
        Cuisine cuisine,
        DateOnly createdOn)
    {
        return new Recipe
        {
            Name = name,
            NameSearch = name.ToLowerInvariant(),
            Description = "Тестовий рецепт",
            CookingTime = cookingTime,
            Servings = 2,
            Category = category,
            Cuisine = cuisine,
            CreatedOn = createdOn
        };
    }

    [Fact]
    public async Task ByCategoryForEmptySetReturnsNoRows()
    {
        var result = await SummaryCalculator
            .ByCategoryAsync(db.Recipes);

        Assert.Empty(result);
    }

    [Fact]
    public async Task RecipesOfOneCategoryMergeIntoSingleRow()
    {
        var category = new Category { Name = "Салати" };
        var cuisine = new Cuisine { Name = "Українська" };

        db.Recipes.AddRange(
            CreateRecipe("Олів'є", 30, category, cuisine,
                new DateOnly(2026, 11, 1)),
            CreateRecipe("Вінегрет", 40, category, cuisine,
                new DateOnly(2026, 11, 2))
        );

        await db.SaveChangesAsync();

        var result = await SummaryCalculator
            .ByCategoryAsync(db.Recipes);

        var row = Assert.Single(result);

        Assert.Equal("Салати", row.Name);
        Assert.Equal(2, row.Count);
        Assert.Equal(70, row.Total);
    }

    [Fact]
    public async Task TotalEqualsSumOfCookingTimes()
    {
        var category = new Category { Name = "Основні страви" };
        var cuisine = new Cuisine { Name = "Українська" };

        db.Recipes.AddRange(
            CreateRecipe("Вареники", 30, category, cuisine,
                new DateOnly(2026, 11, 1)),
            CreateRecipe("Голубці", 60, category, cuisine,
                new DateOnly(2026, 11, 2))
        );

        await db.SaveChangesAsync();

        var result = await SummaryCalculator
            .TotalAsync(db.Recipes);

        Assert.Equal(2, result.Count);
        Assert.Equal(90, result.Total);
    }

    [Fact]
    public async Task RecipesFromDifferentMonthsProduceSeparateRows()
    {
        var category = new Category { Name = "Десерти" };
        var cuisine = new Cuisine { Name = "Українська" };

        db.Recipes.AddRange(
            CreateRecipe("Сирники", 25, category, cuisine,
                new DateOnly(2026, 10, 15)),
            CreateRecipe("Млинці", 40, category, cuisine,
                new DateOnly(2026, 11, 15))
        );

        await db.SaveChangesAsync();

        var result = await SummaryCalculator
            .ByMonthAsync(db.Recipes);

        Assert.Equal(2, result.Count);

        Assert.Equal("10.2026", result[0].Name);
        Assert.Equal(1, result[0].Count);
        Assert.Equal(25, result[0].Total);

        Assert.Equal("11.2026", result[1].Name);
        Assert.Equal(1, result[1].Count);
        Assert.Equal(40, result[1].Total);
    }

    [Fact]
    public async Task SingleRecipeProducesSingleRow()
    {
        var category = new Category { Name = "Перші страви" };
        var cuisine = new Cuisine { Name = "Українська" };

        db.Recipes.Add(
            CreateRecipe("Борщ", 90, category, cuisine,
                new DateOnly(2026, 11, 1))
        );

        await db.SaveChangesAsync();

        var result = await SummaryCalculator
            .ByCategoryAsync(db.Recipes);

        var row = Assert.Single(result);

        Assert.Equal("Перші страви", row.Name);
        Assert.Equal(1, row.Count);
        Assert.Equal(90, row.Total);
    }

    [Fact]
    public async Task TotalForEmptySetReturnsZero()
    {
        var result = await SummaryCalculator
            .TotalAsync(db.Recipes);

        Assert.Equal(0, result.Count);
        Assert.Equal(0, result.Total);
    }

    [Fact]
    public async Task CategoriesAreOrderedByTotalDescending()
    {
        var salads = new Category { Name = "Салати" };
        var soups = new Category { Name = "Перші страви" };
        var cuisine = new Cuisine { Name = "Українська" };

        db.Recipes.AddRange(
            CreateRecipe("Олів'є", 30, salads, cuisine,
                new DateOnly(2026, 11, 1)),
            CreateRecipe("Борщ", 90, soups, cuisine,
                new DateOnly(2026, 11, 2))
        );

        await db.SaveChangesAsync();

        var result = await SummaryCalculator
            .ByCategoryAsync(db.Recipes);

        Assert.Equal(2, result.Count);

        Assert.Equal("Перші страви", result[0].Name);
        Assert.Equal(90, result[0].Total);

        Assert.Equal("Салати", result[1].Name);
        Assert.Equal(30, result[1].Total);
    }
}