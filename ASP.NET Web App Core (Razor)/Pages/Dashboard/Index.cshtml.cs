using ASP.NET_Web_App_Core__Razor_.Data;
using ASP.NET_Web_App_Core__Razor_.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ASP.NET_Web_App_Core__Razor_.Pages.Dashboard
{
    public class IndexModel : PageModel
    {
        private readonly OrderManagementDbContext _context;

        public IndexModel(OrderManagementDbContext context)
        {
            _context = context;
        }

        public string UserName { get; set; } = string.Empty;
        public int TotalItems { get; set; }
        public int TotalAgents { get; set; }
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public List<Order> RecentOrders { get; set; } = new List<Order>();
        public List<Item> TopItems { get; set; } = new List<Item>();

        public async Task<IActionResult> OnGetAsync()
        {
            // Check authentication
            var userName = HttpContext.Session.GetString("UserName");
            if (string.IsNullOrEmpty(userName))
            {
                return RedirectToPage("/Auth/Login");
            }

            UserName = userName;

            // Get statistics
            TotalItems = await _context.Items.CountAsync();
            TotalAgents = await _context.Agents.CountAsync();
            TotalOrders = await _context.Orders.CountAsync();
            TotalRevenue = await _context.Orders.SumAsync(o => o.TotalAmount);

            // Get recent orders
            RecentOrders = await _context.Orders
                .Include(o => o.Agent)
                .OrderByDescending(o => o.OrderDate)
                .Take(5)
                .ToListAsync();

            // Get top items (by price and stock)
            TopItems = await _context.Items
                .OrderByDescending(i => i.Price)
                .Take(5)
                .ToListAsync();

            return Page();
        }
    }
}

