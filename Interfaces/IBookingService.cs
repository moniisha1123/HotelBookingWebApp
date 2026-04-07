using HotelBooking.DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HotelBooking.Interfaces
{
    public interface IBookingService
    {
        Task<BookingResponseDto> CreateAsync(Guid userId, CreateBookingDto dto);

        Task<IEnumerable<BookingDto>> GetUserBookingsAsync(Guid userId);

        Task<bool> CancelAsync(Guid bookingId, Guid userId);
    }
}