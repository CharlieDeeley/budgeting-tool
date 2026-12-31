namespace budget_tool.Web.Data.Models;

public class RecurringExpense
{
    public int Id { get; set; }
    public required string UserId { get; set; }
    public required string Name { get; set; }
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
    public decimal Amount { get; set; }
    public int FrequencyMonths { get; set; } = 1; // 1 monthly, 3 quarterly, 12 yearly
    public DateOnly FirstDueDate { get; set; }
    public DateOnly? EndDate { get; set; }
}