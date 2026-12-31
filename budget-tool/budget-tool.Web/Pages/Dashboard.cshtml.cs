using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Globalization;

namespace budget_tool.Web.Pages;

[Authorize]
public class DashboardModel : PageModel
{
    public record Slice(string Name, decimal Amount, string Colour);

    public IReadOnlyList<Slice> Spending { get; private set; } = [];
    public decimal Total => Spending.Sum(s => s.Amount);
    public string PieGradient { get; private set; } = "";

    public void OnGet()
    {
        // Sample data, in display order. Replace with a database query later.
        Spending =
        [
            new("Rent", 850m, "#14293d"),
            new("Bills", 260m, "#3f7cac"),
            new("Council tax", 142m, "#1d7a5a"),
            new("Automotive", 185m, "#d99a2b")
        ];

        PieGradient = BuildGradient();
    }

    private string BuildGradient()
    {
        if (Total <= 0) return "#c9d6e2 0 100%";

        var stops = new List<string>();
        var start = 0m;

        foreach (var slice in Spending)
        {
            var end = start + slice.Amount / Total * 100;
            stops.Add(string.Create(CultureInfo.InvariantCulture,
                $"{slice.Colour} {start:0.##}% {end:0.##}%"));
            start = end;
        }

        return string.Join(", ", stops);
    }
}