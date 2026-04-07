using HotelBooking.Data;
using HotelBooking.Models;

namespace HotelBooking.Repositories
{
    public class RoomRepository : GenericRepository<Room>
    {
        public RoomRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}