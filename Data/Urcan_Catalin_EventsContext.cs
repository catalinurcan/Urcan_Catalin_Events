using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Urcan_Catalin_Events.Models;

namespace Urcan_Catalin_Events.Data
{
    public class Urcan_Catalin_EventsContext : DbContext
    {
        public Urcan_Catalin_EventsContext (DbContextOptions<Urcan_Catalin_EventsContext> options)
            : base(options)
        {
        }

        public DbSet<Urcan_Catalin_Events.Models.Event> Event { get; set; } = default!;
        public DbSet<Urcan_Catalin_Events.Models.Booking> Booking { get; set; } = default!;
        public DbSet<Urcan_Catalin_Events.Models.User> User { get; set; } = default!;
    }
}
