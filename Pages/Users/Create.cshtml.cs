using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Urcan_Catalin_Events.Data;
using Urcan_Catalin_Events.Models;

namespace Urcan_Catalin_Events.Pages.Users
{
    public class CreateModel : PageModel
    {
        private readonly Urcan_Catalin_Events.Data.Urcan_Catalin_EventsContext _context;

        public CreateModel(Urcan_Catalin_Events.Data.Urcan_Catalin_EventsContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public User User { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.User.Add(User);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
