using ASP.NET_Web_App_Core__Razor_.Data;
using ASP.NET_Web_App_Core__Razor_.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ASP.NET_Web_App_Core__Razor_.Pages.Agents
{
    public class IndexModel : PageModel
    {
        private readonly OrderManagementDbContext _context;

        public IndexModel(OrderManagementDbContext context)
        {
            _context = context;
        }

        public List<Agent> Agents { get; set; } = new List<Agent>();
        public string? SuccessMessage { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            // Check authentication
            var userName = HttpContext.Session.GetString("UserName");
            if (string.IsNullOrEmpty(userName))
            {
                return RedirectToPage("/Auth/Login");
            }

            Agents = await _context.Agents
                .Include(a => a.Orders)
                .OrderByDescending(a => a.CreatedDate)
                .ToListAsync();

            // Check for success message
            if (TempData["SuccessMessage"] != null)
            {
                SuccessMessage = TempData["SuccessMessage"]?.ToString();
            }

            return Page();
        }
    }
}

