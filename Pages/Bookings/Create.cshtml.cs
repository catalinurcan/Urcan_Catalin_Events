using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Urcan_Catalin_Events.Data;
using Urcan_Catalin_Events.Models;

namespace Urcan_Catalin_Events.Pages.Bookings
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
        //ViewData["EventId"] = new SelectList(_context.Event, "ID", "ID");
        //    return Page();

            var eventList = _context.Event.Select(x => new { x.ID, x.Title });
            //var userList = _context.User.Select(y => new { y.ID, y.FullName });

            ViewData["EventID"] = new SelectList(eventList, "ID", "Title");
            ViewData["UserID"] = new SelectList(_context.User, "ID","FullName");
            //ViewData["UserID"] = new SelectList(userList, "ID", "FullName");
            return Page();
        }

        [BindProperty]
        public Booking Booking { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Booking.Add(Booking);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
