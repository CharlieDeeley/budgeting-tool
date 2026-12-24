namespace budget_tool.Web.Data.Models;

public class Category
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string UserId { get; set; }
}