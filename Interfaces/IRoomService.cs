using HotelBooking.DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HotelBooking.Interfaces
{
    public interface IRoomService
    {
        Task<IEnumerable<RoomDto>> GetByHotelIdAsync(Guid hotelId);

        Task<RoomDto> CreateAsync(CreateRoomDto dto);
        Task<RoomDto> UpdateAsync(Guid id, UpdateRoomDto dto);

        Task<bool> DeleteAsync(Guid id);
    }
}