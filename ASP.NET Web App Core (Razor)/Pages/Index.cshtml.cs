using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ASP.NET_Web_App_Core__Razor_.Pages
{
    public class IndexModel : PageModel
    {
        public IActionResult OnGet()
        {
            var userName = HttpContext.Session.GetString("UserName");
            if (!string.IsNullOrEmpty(userName))
            {
                return RedirectToPage("/Dashboard/Index");
            }
            return RedirectToPage("/Auth/Login");
        }
    }
}
