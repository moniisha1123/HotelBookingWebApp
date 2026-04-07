using HotelBooking.DTOs;
using HotelBooking.Interfaces;
using HotelBooking.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HotelBooking.Services
{
    public class HotelService : IHotelService
    {
        private readonly IHotelRepository _hotelRepository;

        public HotelService(IHotelRepository hotelRepository)
        {
            _hotelRepository = hotelRepository;
        }

        public async Task<IEnumerable<HotelDto>> GetAllAsync()
        {
            var hotels = await _hotelRepository.GetAllAsync();
            return hotels.Select(MapToDto);
        }

        public async Task<HotelDto> GetByIdAsync(Guid id)
        {
            var hotel = await _hotelRepository.GetByIdAsync(id);
            return hotel == null ? null : MapToDto(hotel);
        }

        public async Task<IEnumerable<HotelDto>> SearchAsync(string location, decimal? minPrice, decimal? maxPrice)
        {
            var hotels = await _hotelRepository.SearchHotelsAsync(location, minPrice, maxPrice);
            return hotels.Select(MapToDto);
        }

        public async Task<HotelDto> CreateAsync(CreateHotelDto dto)
        {
            ValidateCreate(dto);

            // 🔥 Business Rule: prevent duplicate hotel (Name + Location)
            var existing = await _hotelRepository.FindAsync(h =>
                h.Name.ToLower() == dto.Name.ToLower() &&
                h.Location.ToLower() == dto.Location.ToLower());

            if (existing.Any())
                throw new Exception("Hotel already exists in this location.");

            var hotel = new Hotel
            {
                Id = Guid.NewGuid(),
                Name = dto.Name.Trim(),
                Location = dto.Location.Trim(),
                Description = dto.Description?.Trim()
            };

            await _hotelRepository.AddAsync(hotel);
            await _hotelRepository.SaveChangesAsync();

            return MapToDto(hotel);
        }

        public async Task<HotelDto> UpdateAsync(Guid id, UpdateHotelDto dto)
        {
            ValidateUpdate(dto);

            var hotel = await _hotelRepository.GetByIdAsync(id);
            if (hotel == null) return null;

            hotel.Name = dto.Name.Trim();
            hotel.Location = dto.Location.Trim();
            hotel.Description = dto.Description?.Trim();

            _hotelRepository.Update(hotel);
            await _hotelRepository.SaveChangesAsync();

            return MapToDto(hotel);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var hotel = await _hotelRepository.GetByIdAsync(id);
            if (hotel == null) return false;

            _hotelRepository.Delete(hotel);
            await _hotelRepository.SaveChangesAsync();

            return true;
        }

        // =========================
        // 🔹 PRIVATE HELPERS
        // =========================

        private static HotelDto MapToDto(Hotel h)
        {
            return new HotelDto
            {
                Id = h.Id,
                Name = h.Name,
                Location = h.Location,
                Description = h.Description
            };
        }

        private static void ValidateCreate(CreateHotelDto dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new Exception("Hotel name is required.");

            if (string.IsNullOrWhiteSpace(dto.Location))
                throw new Exception("Location is required.");
        }

        private static void ValidateUpdate(UpdateHotelDto dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new Exception("Hotel name is required.");

            if (string.IsNullOrWhiteSpace(dto.Location))
                throw new Exception("Location is required.");
        }
    }
}