using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace budget_tool.Web.Pages;

public class IndexModel : PageModel
{
    // Signed-in users skip the landing page.
    public IActionResult OnGet() =>
        User.Identity?.IsAuthenticated == true ? RedirectToPage("/Dashboard") : Page();
}