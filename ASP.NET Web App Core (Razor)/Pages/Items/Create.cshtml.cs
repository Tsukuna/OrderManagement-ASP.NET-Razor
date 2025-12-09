using ASP.NET_Web_App_Core__Razor_.Data;
using ASP.NET_Web_App_Core__Razor_.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace ASP.NET_Web_App_Core__Razor_.Pages.Items
{
    public class CreateModel : PageModel
    {
        private readonly OrderManagementDbContext _context;

        public CreateModel(OrderManagementDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public ItemInputModel Item { get; set; } = new ItemInputModel();

        public class ItemInputModel
        {
            [Required(ErrorMessage = "Item name is required")]
            [StringLength(100)]
            public string ItemName { get; set; } = string.Empty;

            [StringLength(50)]
            public string? Size { get; set; }

            [Required(ErrorMessage = "Price is required")]
            [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
            public decimal Price { get; set; }

            [StringLength(500)]
            public string? Description { get; set; }

            [Required(ErrorMessage = "Stock quantity is required")]
            [Range(0, int.MaxValue, ErrorMessage = "Stock quantity must be 0 or greater")]
            public int StockQuantity { get; set; }
        }

        public IActionResult OnGet()
        {
            // Check authentication
            var userName = HttpContext.Session.GetString("UserName");
            if (string.IsNullOrEmpty(userName))
            {
                return RedirectToPage("/Auth/Login");
            }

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

            if (!ModelState.IsValid)
            {
                return Page();
            }

            var newItem = new Item
            {
                ItemName = Item.ItemName,
                Size = Item.Size,
                Price = Item.Price,
                Description = Item.Description,
                StockQuantity = Item.StockQuantity,
                CreatedDate = DateTime.Now
            };

            _context.Items.Add(newItem);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Item '{newItem.ItemName}' has been created successfully!";
            return RedirectToPage("./Index");
        }
    }
}

