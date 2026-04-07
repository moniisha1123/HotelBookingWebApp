using HotelBooking.Common;
using HotelBooking.DTOs;
using HotelBooking.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HotelBooking.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // 🔐 Protected
    public class BookingsController : ControllerBase
    {
        private readonly IBookingService _bookingService;

        public BookingsController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        // 🔑 Get UserId from JWT
        private Guid GetUserId()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)
                         ?? User.FindFirstValue("sub");

            if (string.IsNullOrEmpty(userId))
                throw new UnauthorizedAccessException("Invalid or missing token");

            return Guid.Parse(userId);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateBookingDto dto)
        {
            var userId = GetUserId();

            var result = await _bookingService.CreateAsync(userId, dto);

            return Ok(ApiResponse<object>.SuccessResponse(result));
        }

        [HttpGet]
        public async Task<IActionResult> GetMyBookings()
        {
            var userId = GetUserId();

            var data = await _bookingService.GetUserBookingsAsync(userId);

            return Ok(ApiResponse<object>.SuccessResponse(data));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Cancel(Guid id)
        {
            var userId = GetUserId();

            var result = await _bookingService.CancelAsync(id, userId);

            if (!result)
                return NotFound();

            return Ok(ApiResponse<string>.SuccessResponse("Booking cancelled"));
        }
    }
}