using ASP.NET_Web_App_Core__Razor_.Data;
using ASP.NET_Web_App_Core__Razor_.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ASP.NET_Web_App_Core__Razor_.Pages.Items
{
    public class DeleteModel : PageModel
    {
        private readonly OrderManagementDbContext _context;

        public DeleteModel(OrderManagementDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Item Item { get; set; } = null!;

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

            Item = item;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var userName = HttpContext.Session.GetString("UserName");
            if (string.IsNullOrEmpty(userName))
            {
                return RedirectToPage("/Auth/Login");
            }

            var item = await _context.Items.FindAsync(Item.ItemId);

            if (item != null)
            {
                _context.Items.Remove(item);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Item '{item.ItemName}' has been deleted successfully!";
            }

            return RedirectToPage("./Index");
        }
    }
}

