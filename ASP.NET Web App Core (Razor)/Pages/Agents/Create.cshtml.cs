using ASP.NET_Web_App_Core__Razor_.Data;
using ASP.NET_Web_App_Core__Razor_.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace ASP.NET_Web_App_Core__Razor_.Pages.Agents
{
    public class CreateModel : PageModel
    {
        private readonly OrderManagementDbContext _context;

        public CreateModel(OrderManagementDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public AgentInputModel Agent { get; set; } = new AgentInputModel();

        public class AgentInputModel
        {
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

            var newAgent = new Agent
            {
                AgentName = Agent.AgentName,
                Address = Agent.Address,
                PhoneNumber = Agent.PhoneNumber,
                Email = Agent.Email,
                CreatedDate = DateTime.Now
            };

            _context.Agents.Add(newAgent);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Agent '{newAgent.AgentName}' has been created successfully!";
            return RedirectToPage("./Index");
        }
    }
}

