using System;
using System.Collections.Generic;

namespace HotelBooking.DTOs
{
    // ============================
    // 🔐 AUTH DTOs
    // ============================
    public class RegisterRequestDto
    {
        public string? Name { get; set; }
        public string? Email { get; set; } 
        public string? Password { get; set; } 
    }

    public class LoginRequestDto
    {
        public string? Email { get; set; }
        public string? Password { get; set; } 
    }

    public class AuthResponseDto
    {
        public string? Token { get; set; } 
        public string? Email { get; set; }
        public string? Role { get; set; }
    }


    // ============================
    // 🏨 HOTEL DTOs
    // ============================
    public class HotelDto
    {
        public Guid Id { get; set; }
        public string? Name { get; set; } 
        public string? Location { get; set; }
        public string? Description { get; set; }

        public List<RoomDto>? Rooms { get; set; } 
    }

    public class CreateHotelDto
    {
        public string? Name { get; set; } 
        public string? Location { get; set; }
        public string? Description { get; set; } 
    }

    public class UpdateHotelDto
    {
        public string? Name { get; set; }
        public string? Location { get; set; } 
        public string? Description { get; set; }
    }


    // ============================
    // 🛏️ ROOM DTOs
    // ============================
    public class RoomDto
    {
        public Guid Id { get; set; }
        public Guid HotelId { get; set; }

        public string? RoomNumber { get; set; } 
        public string? Category { get; set; } 

        public decimal? Price { get; set; }
        public int? Capacity { get; set; }

        public bool? IsAvailable { get; set; }
    }

    public class CreateRoomDto
    {
        public Guid HotelId { get; set; }

        public string? RoomNumber { get; set; } 
        public string? Category { get; set; } 

        public decimal Price { get; set; }
        public int Capacity { get; set; }
    }

    public class UpdateRoomDto
    {
        public string? RoomNumber { get; set; } 
        public string? Category { get; set; } 

        public decimal Price { get; set; }
        public int Capacity { get; set; }

        public bool IsAvailable { get; set; }
    }


    // ============================
    // 📅 BOOKING DTOs
    // ============================
    public class BookingDto
    {
        public Guid Id { get; set; }

        public Guid UserId { get; set; }
        public Guid RoomId { get; set; }

        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }

        public string? Status { get; set; } 
    }

    public class CreateBookingDto
    {
        public Guid RoomId { get; set; }

        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
    }

    public class BookingResponseDto
    {
        public Guid BookingId { get; set; }

        public string? HotelName { get; set; }
        public string? RoomNumber { get; set; } 

        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }

        public decimal TotalPrice { get; set; }
        public string? Status { get; set; } 
    }
}