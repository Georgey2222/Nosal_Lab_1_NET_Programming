using Microsoft.EntityFrameworkCore;
using Recipes.Data;
using Recipes.Components;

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

        if (int.TryParse(context.Request.Query["page"], out int page)
            && page > 0)
        {
            context.Session.SetInt32("RecipesPage", page);
        }
        else
        {
            int savedPage = context.Session.GetInt32("RecipesPage") ?? 1;

            context.Response.Redirect($"/recipes?page={savedPage}");
            return;
        }
    }

    await next(context);
});

app.UseAntiforgery();

app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();