using HotelBooking.Common;
using System.Collections.Generic;

namespace HotelBooking.Models
{
    public class Room : BaseEntity
    {
        public Guid HotelId { get; set; }

        public string? RoomNumber { get; set; }

        public RoomCategory Category { get; set; }

        public decimal Price { get; set; }

        public int Capacity { get; set; }

        public bool IsAvailable { get; set; }

        public Hotel? Hotel { get; set; }

        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}