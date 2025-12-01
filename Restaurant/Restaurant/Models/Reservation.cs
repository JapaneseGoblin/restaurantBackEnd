using System.ComponentModel.DataAnnotations;

namespace Restaurant.Models
{
    public class Reservation
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "A vendég nevének megadása kötelező.")]
        [StringLength(100)]
        public string GuestName { get; set; }

        [Required(ErrorMessage = "A vendégek számának megadása kötelező.")]
        [Range(1, 20, ErrorMessage = "A vendégek száma 1 és 20 között lehet.")]
        public int NumberOfGuests { get; set; }

        [Required(ErrorMessage = "A foglalás kezdő időpontja kötelező.")]
        public DateTime ReservationStart { get; set; }

        [Required(ErrorMessage = "A foglalás befejező időpontja kötelező.")]
        public DateTime ReservationEnd { get; set; }

    }
}
