using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace budget_tool.Web.Pages;

[Authorize]
public class DashboardModel : PageModel
{
}