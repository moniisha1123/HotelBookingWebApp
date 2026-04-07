using HotelBooking.Common;
using System.Collections.Generic;

namespace HotelBooking.Models
{
    public class Hotel : BaseEntity
    {
        public string? Name { get; set; }

        public string? Location { get; set; }

        public string? Description { get; set; }

        public ICollection<Room> Rooms { get; set; } = new List<Room>();
    }
}