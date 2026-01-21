using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Urcan_Catalin_Events.Data;
using Urcan_Catalin_Events.Models;

namespace Urcan_Catalin_Events.Pages.Bookings
{
    public class IndexModel : PageModel
    {
        private readonly Urcan_Catalin_Events.Data.Urcan_Catalin_EventsContext _context;

        public IndexModel(Urcan_Catalin_Events.Data.Urcan_Catalin_EventsContext context)
        {
            _context = context;
        }

        public IList<Booking> Booking { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Booking = await _context.Booking.Include(b => b.Event).Include(x => x.User).ToListAsync();
        }
    }
}
