namespace Recipes.Api;

public record RecipeDto(
    int Id,
    string Name,
    string? Description,
    string? Ingredients,
    string? Instructions,
    string Category,
    string Cuisine,
    int CookingTime,
    int Servings,
    DateOnly CreatedOn,
    DateOnly? LastCookedOn
);