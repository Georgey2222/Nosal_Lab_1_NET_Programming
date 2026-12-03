using Microsoft.EntityFrameworkCore;
using Recipes.Data;
using Recipes.Components;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.AspNetCore.Http.HttpResults;
using Recipes.Api;
using Recipes.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseStaticWebAssets();

builder.Services.AddDbContextFactory<RecipesContext>(o =>
    o.UseSqlite(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddQuickGridEntityFrameworkAdapter();

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();
builder.Services.AddHttpContextAccessor();

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddOpenApi();

var app = builder.Build();

var factory = app.Services
    .GetRequiredService<IDbContextFactory<RecipesContext>>();

await using (var db = await factory.CreateDbContextAsync())
{
    await db.Database.MigrateAsync();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseWhen(
    context => !context.Request.Path.StartsWithSegments("/api"),
    branch => branch.UseStatusCodePagesWithReExecute(
        "/not-found",
        createScopeForStatusCodePages: true
    )
);

app.UseHttpsRedirection();

app.UseSession();

app.Use(async (context, next) =>
{
    if (context.Request.Path.Equals(
        "/recipes", StringComparison.OrdinalIgnoreCase)
        && HttpMethods.IsGet(context.Request.Method))
    {
        await context.Session.LoadAsync();

        if (int.TryParse(context.Request.Query["page"],
            out int page) && page > 0)
        {
            context.Session.SetInt32("RecipesPage", page);
        }
        else
        {
            int savedPage = context.Request.Query.Count > 0
                ? 1
                : context.Session.GetInt32("RecipesPage") ?? 1;

            var parameters = context.Request.Query
                .Where(q => !string.Equals(q.Key, "page",
                    StringComparison.OrdinalIgnoreCase))
                .ToDictionary(
                    q => q.Key,
                    q => (string?)q.Value.ToString()
                );

            parameters["page"] = savedPage.ToString();

            string url = QueryHelpers.AddQueryString(
                "/recipes", parameters);

            context.Response.Redirect(url);
            return;
        }
    }

    await next(context);
});

app.UseAntiforgery();

app.MapStaticAssets();

app.MapGet("/", () => Results.Redirect("/recipes"));

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

var api = app.MapGroup("/api");

api.MapGet("/recipes",
    async Task<Ok<List<RecipeDto>>> (
        IDbContextFactory<RecipesContext> factory) =>
    {
        await using var db =
            await factory.CreateDbContextAsync();

        var data = await db.Recipes
            .OrderBy(r => r.Id)
            .Select(r => new RecipeDto(
                r.Id,
                r.Name,
                r.Description,
                r.Ingredients,
                r.Instructions,
                r.Category!.Name,
                r.Cuisine!.Name,
                r.CookingTime,
                r.Servings,
                r.CreatedOn,
                r.LastCookedOn
            ))
            .ToListAsync();

        return TypedResults.Ok(data);
    });

api.MapGet("/recipes/{id:int}",
    async Task<Results<Ok<RecipeDto>, NotFound>> (
        int id,
        IDbContextFactory<RecipesContext> factory) =>
    {
        await using var db =
            await factory.CreateDbContextAsync();

        var recipe = await db.Recipes
            .Where(r => r.Id == id)
            .Select(r => new RecipeDto(
                r.Id,
                r.Name,
                r.Description,
                r.Ingredients,
                r.Instructions,
                r.Category!.Name,
                r.Cuisine!.Name,
                r.CookingTime,
                r.Servings,
                r.CreatedOn,
                r.LastCookedOn
            ))
            .FirstOrDefaultAsync();

        return recipe is null
            ? TypedResults.NotFound()
            : TypedResults.Ok(recipe);
    });

api.MapGet("/summary",
    async Task<Ok<List<SummaryRow>>> (
        IDbContextFactory<RecipesContext> factory) =>
    {
        await using var db =
            await factory.CreateDbContextAsync();

        var summary = await SummaryCalculator
            .ByCategoryAsync(db.Recipes);

        return TypedResults.Ok(summary);
    });

app.Run();