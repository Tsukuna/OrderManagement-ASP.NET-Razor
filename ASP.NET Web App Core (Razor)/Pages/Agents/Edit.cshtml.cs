using ASP.NET_Web_App_Core__Razor_.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace ASP.NET_Web_App_Core__Razor_.Pages.Agents
{
    public class EditModel : PageModel
    {
        private readonly OrderManagementDbContext _context;

        public EditModel(OrderManagementDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public AgentInputModel Agent { get; set; } = new AgentInputModel();
        
        public DateTime? CreatedDate { get; set; }

        public class AgentInputModel
        {
            public int AgentId { get; set; }

            [Required(ErrorMessage = "Agent name is required")]
            [StringLength(100)]
            public string AgentName { get; set; } = string.Empty;

            [Required(ErrorMessage = "Address is required")]
            [StringLength(200)]
            public string Address { get; set; } = string.Empty;

            [StringLength(20)]
            public string? PhoneNumber { get; set; }

            [StringLength(100)]
            [EmailAddress(ErrorMessage = "Invalid email format")]
            public string? Email { get; set; }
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

            var agent = await _context.Agents.FirstOrDefaultAsync(m => m.AgentId == id);

            if (agent == null)
            {
                return NotFound();
            }

            Agent = new AgentInputModel
            {
                AgentId = agent.AgentId,
                AgentName = agent.AgentName,
                Address = agent.Address,
                PhoneNumber = agent.PhoneNumber,
                Email = agent.Email
            };

            CreatedDate = agent.CreatedDate;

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

            var agentToUpdate = await _context.Agents.FindAsync(Agent.AgentId);

            if (agentToUpdate == null)
            {
                return NotFound();
            }

            agentToUpdate.AgentName = Agent.AgentName;
            agentToUpdate.Address = Agent.Address;
            agentToUpdate.PhoneNumber = Agent.PhoneNumber;
            agentToUpdate.Email = Agent.Email;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Agent '{agentToUpdate.AgentName}' has been updated successfully!";
            return RedirectToPage("./Index");
        }
    }
}

