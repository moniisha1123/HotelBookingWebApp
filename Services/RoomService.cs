using HotelBooking.DTOs;
using HotelBooking.Interfaces;
using HotelBooking.Models;
using HotelBooking.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HotelBooking.Services
{
    public class RoomService : IRoomService
    {
        private readonly RoomRepository _roomRepository;

        public RoomService(RoomRepository roomRepository)
        {
            _roomRepository = roomRepository;
        }

        public async Task<IEnumerable<RoomDto>> GetByHotelIdAsync(Guid hotelId)
        {
            var rooms = await _roomRepository.FindAsync(r => r.HotelId == hotelId);

            return rooms.Select(r => new RoomDto
            {
                Id = r.Id,
                HotelId = r.HotelId,
                RoomNumber = r.RoomNumber,
                Category = r.Category.ToString(),
                Price = r.Price,
                Capacity = r.Capacity,
                IsAvailable = r.IsAvailable
            });
        }

        public async Task<RoomDto> CreateAsync(CreateRoomDto dto)
        {
            var room = new Room
            {
                Id = Guid.NewGuid(),
                HotelId = dto.HotelId,
                RoomNumber = dto.RoomNumber,
                Category = Enum.Parse<RoomCategory>(dto.Category),
                Price = dto.Price,
                Capacity = dto.Capacity,
                IsAvailable = true
            };

            await _roomRepository.AddAsync(room);
            await _roomRepository.SaveChangesAsync();

            return new RoomDto
            {
                Id = room.Id,
                HotelId = room.HotelId,
                RoomNumber = room.RoomNumber,
                Category = room.Category.ToString(),
                Price = room.Price,
                Capacity = room.Capacity,
                IsAvailable = room.IsAvailable
            };
        }

        public async Task<RoomDto> UpdateAsync(Guid id, UpdateRoomDto dto)
        {
            var room = await _roomRepository.GetByIdAsync(id);
            if (room == null) return null;

            room.RoomNumber = dto.RoomNumber;
            room.Category = Enum.Parse<RoomCategory>(dto.Category);
            room.Price = dto.Price;
            room.Capacity = dto.Capacity;
            room.IsAvailable = dto.IsAvailable;

            _roomRepository.Update(room);
            await _roomRepository.SaveChangesAsync();

            return new RoomDto
            {
                Id = room.Id,
                HotelId = room.HotelId,
                RoomNumber = room.RoomNumber,
                Category = room.Category.ToString(),
                Price = room.Price,
                Capacity = room.Capacity,
                IsAvailable = room.IsAvailable
            };
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var room = await _roomRepository.GetByIdAsync(id);
            if (room == null) return false;

            _roomRepository.Delete(room);
            await _roomRepository.SaveChangesAsync();

            return true;
        }
    }
}