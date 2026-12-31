namespace budget_tool.Web.Data.Models;

public class MonthlyPayment
{
    public int Id { get; set; }
    public int RecurringExpenseId { get; set; }
    public RecurringExpense RecurringExpense { get; set; } = null!;
    public DateOnly DueDate { get; set; }
    public decimal ExpectedAmount { get; set; } // copied when created
    public decimal? PaidAmount { get; set; }    // bills can differ
    public DateOnly? PaidDate { get; set; }     // null means unpaid
}