using ASP.NET_Web_App_Core__Razor_.Data;
using ASP.NET_Web_App_Core__Razor_.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace ASP.NET_Web_App_Core__Razor_.Pages.Orders
{
    public class CreateModel : PageModel
    {
        private readonly OrderManagementDbContext _context;

        public CreateModel(OrderManagementDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public OrderInputModel OrderInput { get; set; } = new OrderInputModel();

        public SelectList AgentsList { get; set; } = null!;
        public List<ItemViewModel> Items { get; set; } = new List<ItemViewModel>();

        public class OrderInputModel
        {
            [Required(ErrorMessage = "Please select an agent")]
            public int AgentId { get; set; }

            [Required]
            public string OrderStatus { get; set; } = "Pending";

            [StringLength(500)]
            public string? Notes { get; set; }

            public List<OrderItemInput> OrderItems { get; set; } = new List<OrderItemInput>();
        }

        public class OrderItemInput
        {
            [Required]
            public int ItemId { get; set; }

            [Required]
            [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
            public int Quantity { get; set; }

            [Required]
            [Range(0.01, double.MaxValue, ErrorMessage = "Unit amount must be greater than 0")]
            public decimal UnitAmount { get; set; }
        }

        public class ItemViewModel
        {
            public int ItemId { get; set; }
            public string ItemName { get; set; } = string.Empty;
            public decimal Price { get; set; }
        }

        public async Task<IActionResult> OnGetAsync()
        {
            // Check authentication
            var userName = HttpContext.Session.GetString("UserName");
            if (string.IsNullOrEmpty(userName))
            {
                return RedirectToPage("/Auth/Login");
            }

            await LoadDropdownsAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Check authentication
            var userName = HttpContext.Session.GetString("UserName");
            if (string.IsNullOrEmpty(userName))
            {
                return RedirectToPage("/Auth/Login");
            }

            if (!ModelState.IsValid || OrderInput.OrderItems == null || OrderInput.OrderItems.Count == 0)
            {
                await LoadDropdownsAsync();
                return Page();
            }

            var userId = HttpContext.Session.GetInt32("UserId");

            // Calculate total amount
            decimal totalAmount = OrderInput.OrderItems.Sum(item => item.Quantity * item.UnitAmount);

            // Create order
            var newOrder = new Order
            {
                OrderDate = DateTime.Now,
                AgentId = OrderInput.AgentId,
                UserId = userId,
                OrderStatus = OrderInput.OrderStatus,
                TotalAmount = totalAmount,
                Notes = OrderInput.Notes
            };

            _context.Orders.Add(newOrder);
            await _context.SaveChangesAsync();

            // Create order details
            foreach (var item in OrderInput.OrderItems)
            {
                var orderDetail = new OrderDetail
                {
                    OrderId = newOrder.OrderId,
                    ItemId = item.ItemId,
                    Quantity = item.Quantity,
                    UnitAmount = item.UnitAmount
                };
                _context.OrderDetails.Add(orderDetail);
            }

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Order #{newOrder.OrderId} has been created successfully with {OrderInput.OrderItems.Count} items!";
            return RedirectToPage("./Index");
        }

        private async Task LoadDropdownsAsync()
        {
            var agents = await _context.Agents.OrderBy(a => a.AgentName).ToListAsync();
            AgentsList = new SelectList(agents, "AgentId", "AgentName");

            Items = await _context.Items
                .OrderBy(i => i.ItemName)
                .Select(i => new ItemViewModel
                {
                    ItemId = i.ItemId,
                    ItemName = i.ItemName,
                    Price = i.Price
                })
                .ToListAsync();
        }
    }
}

