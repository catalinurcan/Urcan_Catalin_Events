using Microsoft.AspNetCore.Identity;

namespace Urcan_Catalin_Events.Models
{
    public class Booking
    {
        public int Id { get; set; }

        public int EventId { get; set; }

        public string UserId { get; set; }

        public DateTime BookedAt { get; set; }
    }
}
