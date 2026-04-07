using HotelBooking.Data;
using HotelBooking.Models;

namespace HotelBooking.Repositories
{
    public class BookingRepository : GenericRepository<Booking>
    {
        public BookingRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}