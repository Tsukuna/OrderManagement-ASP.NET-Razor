using ASP.NET_Web_App_Core__Razor_.Data;
using ASP.NET_Web_App_Core__Razor_.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ASP.NET_Web_App_Core__Razor_.Pages.Orders
{
    public class IndexModel : PageModel
    {
        private readonly OrderManagementDbContext _context;

        public IndexModel(OrderManagementDbContext context)
        {
            _context = context;
        }

        public List<Order> Orders { get; set; } = new List<Order>();
        public string? SuccessMessage { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            // Check authentication
            var userName = HttpContext.Session.GetString("UserName");
            if (string.IsNullOrEmpty(userName))
            {
                return RedirectToPage("/Auth/Login");
            }

            Orders = await _context.Orders
                .Include(o => o.Agent)
                .Include(o => o.User)
                .Include(o => o.OrderDetails)
                .OrderByDescending(o => o.OrderDate)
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

