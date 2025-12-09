using ASP.NET_Web_App_Core__Razor_.Data;
using ASP.NET_Web_App_Core__Razor_.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ASP.NET_Web_App_Core__Razor_.Pages.Agents
{
    public class DeleteModel : PageModel
    {
        private readonly OrderManagementDbContext _context;

        public DeleteModel(OrderManagementDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Agent Agent { get; set; } = null!;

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

            var agent = await _context.Agents
                .Include(a => a.Orders)
                .FirstOrDefaultAsync(m => m.AgentId == id);

            if (agent == null)
            {
                return NotFound();
            }

            Agent = agent;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var userName = HttpContext.Session.GetString("UserName");
            if (string.IsNullOrEmpty(userName))
            {
                return RedirectToPage("/Auth/Login");
            }

            var agent = await _context.Agents.FindAsync(Agent.AgentId);

            if (agent != null)
            {
                _context.Agents.Remove(agent);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Agent '{agent.AgentName}' has been deleted successfully!";
            }

            return RedirectToPage("./Index");
        }
    }
}

