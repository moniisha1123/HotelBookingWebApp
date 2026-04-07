using HotelBooking.Common;
using HotelBooking.Enums;
using System;

namespace HotelBooking.Models
{
    public class Booking : BaseEntity
    {
        public Guid UserId { get; set; }

        public Guid RoomId { get; set; }

        public DateTime CheckInDate { get; set; }

        public DateTime CheckOutDate { get; set; }

        public BookingStatus Status { get; set; }

        public User? User{ get; set; }

        public Room? Room { get; set; }
    }
}