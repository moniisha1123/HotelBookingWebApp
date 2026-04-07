using HotelBooking.Common;
using HotelBooking.DTOs;
using HotelBooking.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelBooking.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HotelsController : ControllerBase
    {
        private readonly IHotelService _hotelService;

        public HotelsController(IHotelService hotelService)
        {
            _hotelService = hotelService;
        }

        // 🔓 Public (or authenticated users)
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _hotelService.GetAllAsync();
            return Ok(ApiResponse<object>.SuccessResponse(data));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var data = await _hotelService.GetByIdAsync(id);
            if (data == null) return NotFound();

            return Ok(ApiResponse<object>.SuccessResponse(data));
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search(string location, decimal? minPrice, decimal? maxPrice)
        {
            var data = await _hotelService.SearchAsync(location, minPrice, maxPrice);
            return Ok(ApiResponse<object>.SuccessResponse(data));
        }

        // 🔐 ADMIN ONLY → CREATE HOTEL
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateHotelDto dto)
        {
            var data = await _hotelService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(Get),
                new { id = data.Id },
                ApiResponse<object>.SuccessResponse(data)
            );
        }

        // 🔐 ADMIN ONLY → UPDATE HOTEL
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateHotelDto dto)
        {
            var data = await _hotelService.UpdateAsync(id, dto);
            if (data == null) return NotFound();

            return Ok(ApiResponse<object>.SuccessResponse(data));
        }

        // 🔐 ADMIN ONLY → DELETE HOTEL
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _hotelService.DeleteAsync(id);
            if (!result) return NotFound();

            return Ok(ApiResponse<string>.SuccessResponse("Deleted successfully"));
        }
    }
}