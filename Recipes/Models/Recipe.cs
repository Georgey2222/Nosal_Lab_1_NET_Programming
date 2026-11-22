namespace Recipes.Models;

public class Recipe
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public int CookingTime { get; set; }
    public int Servings { get; set; }
    public DateOnly CreatedOn { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public DateOnly? LastCookedOn { get; set; }
}