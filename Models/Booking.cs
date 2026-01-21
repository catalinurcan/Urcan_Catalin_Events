using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Urcan_Catalin_Events.Models
{
    public class Booking
    {
        public int ID { get; set; }
        public int? UserID { get; set; }
        public User? User { get; set; }
        public int? EventID { get; set; }
        public Event? Event { get; set; }
        [DataType(DataType.Date)]
        public DateTime BookedAt { get; set; }
    }
}
