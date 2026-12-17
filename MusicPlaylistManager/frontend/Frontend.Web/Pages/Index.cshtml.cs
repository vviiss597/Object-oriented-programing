using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Frontend.Web.Pages;

public class IndexModel : PageModel
{
    //IActionResult --> return a page direct instruction
    public IActionResult OnGet()
    {
        return RedirectToPage("/Songs/Index");
    }
}
