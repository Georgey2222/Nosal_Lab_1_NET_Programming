
using System.ComponentModel.DataAnnotations;

namespace Recipes.Models;

public class Recipe
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Вкажіть назву рецепта")]
    [StringLength(200, ErrorMessage = "Назва не може перевищувати 200 символів")]
    public string Name { get; set; } = "";

    public string NameSearch { get; set; } = "";

    [StringLength(2000, ErrorMessage = "Опис не може перевищувати 2000 символів")]
    public string? Description { get; set; }

    [StringLength(4000, ErrorMessage = "Перелік інгредієнтів не може перевищувати 4000 символів")]
    public string? Ingredients { get; set; }

    [StringLength(10000, ErrorMessage = "Інструкція не може перевищувати 10000 символів")]
    public string? Instructions { get; set; }

    [Range(1, 1440, ErrorMessage = "Час приготування має бути від 1 до 1440 хвилин")]
    public int CookingTime { get; set; }

    [Range(1, 100, ErrorMessage = "Кількість порцій має бути від 1 до 100")]
    public int Servings { get; set; }

    public DateOnly CreatedOn { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    public DateOnly? LastCookedOn { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Оберіть категорію")]
    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Оберіть кухню")]
    public int CuisineId { get; set; }
    public Cuisine? Cuisine { get; set; }
}
