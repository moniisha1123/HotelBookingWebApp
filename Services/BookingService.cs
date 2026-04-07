using HotelBooking.DTOs;
using HotelBooking.Enums;
using HotelBooking.Interfaces;
using HotelBooking.Models;
using HotelBooking.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HotelBooking.Services
{
    public class BookingService : IBookingService
    {
        private readonly IGenericRepository<Booking> _bookingRepository;
        private readonly IGenericRepository<Room> _roomRepository;
        private readonly IGenericRepository<Hotel> _hotelRepository;

        public BookingService(
       IGenericRepository<Booking> bookingRepository,
       IGenericRepository<Room> roomRepository,
       IGenericRepository<Hotel> hotelRepository)
        {
            _bookingRepository = bookingRepository;
            _roomRepository = roomRepository;
            _hotelRepository = hotelRepository;
        }

        public async Task<BookingResponseDto> CreateAsync(Guid userId, CreateBookingDto dto)
        {
            var room = await _roomRepository.GetByIdAsync(dto.RoomId);
            if (room == null)
                throw new Exception("Room not found");

            // ❗ DATE VALIDATION
            if (dto.CheckInDate >= dto.CheckOutDate)
                throw new Exception("Invalid date range");

            // ❗ CHECK FOR DOUBLE BOOKING
            var existingBookings = await _bookingRepository.FindAsync(b =>
                b.RoomId == dto.RoomId &&
                b.Status != BookingStatus.Cancelled &&
                (
                    dto.CheckInDate < b.CheckOutDate &&
                    dto.CheckOutDate > b.CheckInDate
                )
            );

            if (existingBookings.Any())
                throw new Exception("Room already booked for selected dates");

            // 💰 CALCULATE PRICE
            var totalDays = (dto.CheckOutDate - dto.CheckInDate).Days;
            var totalPrice = totalDays * room.Price;

            // 📝 CREATE BOOKING
            var booking = new Booking
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                RoomId = room.Id,
                CheckInDate = dto.CheckInDate,
                CheckOutDate = dto.CheckOutDate,
                Status = BookingStatus.Confirmed
            };

            await _bookingRepository.AddAsync(booking);
            await _bookingRepository.SaveChangesAsync();

            var hotel = await _hotelRepository.GetByIdAsync(room.HotelId);

            return new BookingResponseDto
            {
                BookingId = booking.Id,
                HotelName = hotel?.Name,
                RoomNumber = room.RoomNumber,
                CheckInDate = booking.CheckInDate,
                CheckOutDate = booking.CheckOutDate,
                TotalPrice = totalPrice,
                Status = booking.Status.ToString()
            };
        }

        public async Task<IEnumerable<BookingDto>> GetUserBookingsAsync(Guid userId)
        {
            var bookings = await _bookingRepository.FindAsync(b => b.UserId == userId);

            return bookings.Select(b => new BookingDto
            {
                Id = b.Id,
                UserId = b.UserId,
                RoomId = b.RoomId,
                CheckInDate = b.CheckInDate,
                CheckOutDate = b.CheckOutDate,
                Status = b.Status.ToString()
            });
        }

        public async Task<bool> CancelAsync(Guid bookingId, Guid userId)
        {
            var booking = await _bookingRepository.GetByIdAsync(bookingId);

            if (booking == null || booking.UserId != userId)
                return false;

            booking.Status = BookingStatus.Cancelled;

            _bookingRepository.Update(booking);
            await _bookingRepository.SaveChangesAsync();

            return true;
        }
    }
}