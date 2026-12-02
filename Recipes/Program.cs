using Microsoft.EntityFrameworkCore;
using Recipes.Data;
using Recipes.Components;
using Microsoft.AspNetCore.WebUtilities;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContextFactory<RecipesContext>(o =>
    o.UseSqlite("Data Source=recipes.db"));

builder.Services.AddQuickGridEntityFrameworkAdapter();

// Налаштування сесій
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();
builder.Services.AddHttpContextAccessor();

// Налаштування компонентів Blazor
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// Налаштування обробки HTTP-запитів
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute(
    "/not-found",
    createScopeForStatusCodePages: true
);

app.UseHttpsRedirection();

// Підключення сесій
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

app.Run();