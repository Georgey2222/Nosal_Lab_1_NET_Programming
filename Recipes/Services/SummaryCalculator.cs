using Microsoft.EntityFrameworkCore;
using Recipes.Models;

namespace Recipes.Services;

public record SummaryRow(
    string Name,
    int Count,
    int Total
);

public static class SummaryCalculator
{
    // Групування за категоріями
    public static async Task<List<SummaryRow>> ByCategoryAsync(
        IQueryable<Recipe> query)
    {
        return await query
            .GroupBy(r => r.Category!.Name)
            .OrderByDescending(g => g.Sum(r => r.CookingTime))
            .Select(g => new SummaryRow(
                g.Key,
                g.Count(),
                g.Sum(r => r.CookingTime)
            ))
            .ToListAsync();
    }

    public static async Task<List<SummaryRow>> ByMonthAsync(
        IQueryable<Recipe> query)
    {
        var raw = await query
            .GroupBy(r => new
            {
                r.CreatedOn.Year,
                r.CreatedOn.Month
            })
            .Select(g => new
            {
                g.Key.Year,
                g.Key.Month,
                Count = g.Count(),
                Total = g.Sum(r => r.CookingTime)
            })
            .ToListAsync();

        return raw
            .OrderBy(r => r.Year)
            .ThenBy(r => r.Month)
            .Select(r => new SummaryRow(
                $"{r.Month:D2}.{r.Year}",
                r.Count,
                r.Total
            ))
            .ToList();
    }

    // Загальний підсумок
    public static async Task<SummaryRow> TotalAsync(
        IQueryable<Recipe> query)
    {
        return new SummaryRow(
            "Усього",
            await query.CountAsync(),
            await query.SumAsync(r => r.CookingTime)
        );
    }
}