using HotelBooking.DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HotelBooking.Interfaces
{
    public interface IHotelService
    {
        Task<IEnumerable<HotelDto>> GetAllAsync();
        Task<HotelDto> GetByIdAsync(Guid id);

        Task<IEnumerable<HotelDto>> SearchAsync(string location, decimal? minPrice, decimal? maxPrice);

        Task<HotelDto> CreateAsync(CreateHotelDto dto);
        Task<HotelDto> UpdateAsync(Guid id, UpdateHotelDto dto);

        Task<bool> DeleteAsync(Guid id);
    }
}