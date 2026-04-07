using HotelBooking.DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HotelBooking.Interfaces
{
    public interface IUserService
    {
        Task<IEnumerable<AuthResponseDto>> GetAllUsersAsync();
        Task<AuthResponseDto?> GetUserByIdAsync(Guid id);
        Task<bool> DeleteUserAsync(Guid id);
    }
}