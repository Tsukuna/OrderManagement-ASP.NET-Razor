using ASP.NET_Web_App_Core__Razor_.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace ASP.NET_Web_App_Core__Razor_.Pages.Items
{
    public class EditModel : PageModel
    {
        private readonly OrderManagementDbContext _context;

        public EditModel(OrderManagementDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public ItemInputModel Item { get; set; } = new ItemInputModel();
        
        public DateTime? CreatedDate { get; set; }

        public class ItemInputModel
        {
            public int ItemId { get; set; }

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

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            var userName = HttpContext.Session.GetString("UserName");
            if (string.IsNullOrEmpty(userName))
            {
                return RedirectToPage("/Auth/Login");
            }

            if (id == null)
            {
                return NotFound();
            }

            var item = await _context.Items.FirstOrDefaultAsync(m => m.ItemId == id);

            if (item == null)
            {
                return NotFound();
            }

            Item = new ItemInputModel
            {
                ItemId = item.ItemId,
                ItemName = item.ItemName,
                Size = item.Size,
                Price = item.Price,
                Description = item.Description,
                StockQuantity = item.StockQuantity
            };

            CreatedDate = item.CreatedDate;

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var userName = HttpContext.Session.GetString("UserName");
            if (string.IsNullOrEmpty(userName))
            {
                return RedirectToPage("/Auth/Login");
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            var itemToUpdate = await _context.Items.FindAsync(Item.ItemId);

            if (itemToUpdate == null)
            {
                return NotFound();
            }

            itemToUpdate.ItemName = Item.ItemName;
            itemToUpdate.Size = Item.Size;
            itemToUpdate.Price = Item.Price;
            itemToUpdate.Description = Item.Description;
            itemToUpdate.StockQuantity = Item.StockQuantity;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Item '{itemToUpdate.ItemName}' has been updated successfully!";
            return RedirectToPage("./Index");
        }
    }
}

