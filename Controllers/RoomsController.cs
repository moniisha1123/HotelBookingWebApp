using HotelBooking.Common;
using HotelBooking.DTOs;
using HotelBooking.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HotelBooking.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoomsController : ControllerBase
    {
        private readonly IRoomService _roomService;

        public RoomsController(IRoomService roomService)
        {
            _roomService = roomService;
        }

        [HttpGet("hotel/{hotelId}")]
        public async Task<IActionResult> GetByHotel(Guid hotelId)
        {
            var data = await _roomService.GetByHotelIdAsync(hotelId);
            return Ok(ApiResponse<object>.SuccessResponse(data));
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateRoomDto dto)
        {
            var data = await _roomService.CreateAsync(dto);
            return Ok(ApiResponse<object>.SuccessResponse(data));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, UpdateRoomDto dto)
        {
            var data = await _roomService.UpdateAsync(id, dto);
            if (data == null) return NotFound();

            return Ok(ApiResponse<object>.SuccessResponse(data));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _roomService.DeleteAsync(id);
            if (!result) return NotFound();

            return Ok(ApiResponse<string>.SuccessResponse("Deleted"));
        }
    }
}