using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Urcan_Catalin_Events.Models
{
    public class Event
    {
        public int ID { get; set; }

        [Display(Name = "Event Title")]
        public string Title { get; set; }
        public string Holder { get; set; }
        public string Location { get; set; }

        [Column(TypeName = "decimal(6, 2)")]
        public decimal Price { get; set; }

        [DataType(DataType.Date)]
        public DateTime PublishingDate { get; set; }

        public int TotalSeats { get; set; }
        public int AvailableSeats { get; set; }
        public ICollection<Booking>? Bookings { get; set; }
    }
}
