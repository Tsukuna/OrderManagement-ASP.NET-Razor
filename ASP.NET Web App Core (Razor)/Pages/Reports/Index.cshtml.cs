using ASP.NET_Web_App_Core__Razor_.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ASP.NET_Web_App_Core__Razor_.Pages.Reports
{
    public class IndexModel : PageModel
    {
        private readonly OrderManagementDbContext _context;

        public IndexModel(OrderManagementDbContext context)
        {
            _context = context;
        }

        // Summary Statistics
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalItemsSold { get; set; }
        public int ActiveAgents { get; set; }

        // Best Selling Items
        public List<BestSellingItemViewModel> BestSellingItems { get; set; } = new List<BestSellingItemViewModel>();

        // Customer Purchases
        public List<CustomerPurchaseViewModel> CustomerPurchases { get; set; } = new List<CustomerPurchaseViewModel>();
        public List<CustomerPurchaseDetailViewModel> CustomerPurchaseDetails { get; set; } = new List<CustomerPurchaseDetailViewModel>();

        public class BestSellingItemViewModel
        {
            public string ItemName { get; set; } = string.Empty;
            public int TotalQuantitySold { get; set; }
            public int TotalOrders { get; set; }
            public decimal TotalRevenue { get; set; }
            public decimal AveragePrice { get; set; }
        }

        public class CustomerPurchaseViewModel
        {
            public string AgentName { get; set; } = string.Empty;
            public int TotalOrders { get; set; }
            public int TotalItemsPurchased { get; set; }
            public decimal TotalAmountSpent { get; set; }
            public string MostPurchasedItem { get; set; } = string.Empty;
        }

        public class CustomerPurchaseDetailViewModel
        {
            public string AgentName { get; set; } = string.Empty;
            public string ItemName { get; set; } = string.Empty;
            public int TotalQuantity { get; set; }
            public decimal TotalSpent { get; set; }
            public int OrderCount { get; set; }
        }

        public async Task<IActionResult> OnGetAsync()
        {
            // Check authentication
            var userName = HttpContext.Session.GetString("UserName");
            if (string.IsNullOrEmpty(userName))
            {
                return RedirectToPage("/Auth/Login");
            }

            // Get summary statistics
            TotalOrders = await _context.Orders.CountAsync();
            TotalRevenue = await _context.Orders.SumAsync(o => o.TotalAmount);
            TotalItemsSold = await _context.OrderDetails.SumAsync(od => od.Quantity);
            ActiveAgents = await _context.Agents.CountAsync(a => a.Orders.Any());

            // Get best selling items
            BestSellingItems = await _context.OrderDetails
                .GroupBy(od => new { od.ItemId, od.Item.ItemName })
                .Select(g => new BestSellingItemViewModel
                {
                    ItemName = g.Key.ItemName,
                    TotalQuantitySold = g.Sum(od => od.Quantity),
                    TotalOrders = g.Count(),
                    TotalRevenue = g.Sum(od => od.Quantity * od.UnitAmount),
                    AveragePrice = g.Average(od => od.UnitAmount)
                })
                .OrderByDescending(x => x.TotalQuantitySold)
                .Take(10)
                .ToListAsync();

            // Get customer purchases (agent-based)
            var agentPurchases = await _context.Orders
                .Include(o => o.Agent)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Item)
                .ToListAsync();

            CustomerPurchases = agentPurchases
                .GroupBy(o => new { o.AgentId, o.Agent.AgentName })
                .Select(g => new CustomerPurchaseViewModel
                {
                    AgentName = g.Key.AgentName,
                    TotalOrders = g.Count(),
                    TotalItemsPurchased = g.Sum(o => o.OrderDetails.Sum(od => od.Quantity)),
                    TotalAmountSpent = g.Sum(o => o.TotalAmount),
                    MostPurchasedItem = g.SelectMany(o => o.OrderDetails)
                        .GroupBy(od => od.Item.ItemName)
                        .OrderByDescending(ig => ig.Sum(od => od.Quantity))
                        .Select(ig => ig.Key)
                        .FirstOrDefault() ?? "N/A"
                })
                .OrderByDescending(x => x.TotalAmountSpent)
                .ToList();

            // Get customer purchase details
            CustomerPurchaseDetails = await _context.OrderDetails
                .Include(od => od.Order)
                    .ThenInclude(o => o.Agent)
                .Include(od => od.Item)
                .GroupBy(od => new
                {
                    od.Order.AgentId,
                    AgentName = od.Order.Agent.AgentName,
                    od.ItemId,
                    od.Item.ItemName
                })
                .Select(g => new CustomerPurchaseDetailViewModel
                {
                    AgentName = g.Key.AgentName,
                    ItemName = g.Key.ItemName,
                    TotalQuantity = g.Sum(od => od.Quantity),
                    TotalSpent = g.Sum(od => od.Quantity * od.UnitAmount),
                    OrderCount = g.Select(od => od.OrderId).Distinct().Count()
                })
                .OrderBy(x => x.AgentName)
                .ThenByDescending(x => x.TotalQuantity)
                .ToListAsync();

            return Page();
        }
    }
}

