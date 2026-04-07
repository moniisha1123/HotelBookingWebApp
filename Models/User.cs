using HotelBooking.Common;
using HotelBooking.Enums;
using System.Collections.Generic;

namespace HotelBooking.Models
{
    public class User : BaseEntity
    {
        public string? Name { get; set; }

        public string? Email { get; set; }

        public string? Password { get; set; }

        public UserRole Role { get; set; }

        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}