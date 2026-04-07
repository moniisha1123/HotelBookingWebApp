using HotelBooking.DTOs;
using HotelBooking.Enums;
using HotelBooking.Helpers;
using HotelBooking.Interfaces;
using HotelBooking.Models;
using HotelBooking.Repositories;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace HotelBooking.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserRepository _userRepository;
        private readonly PasswordHasher _passwordHasher;
        private readonly JwtHelper _jwtHelper;

        public AuthService(
            UserRepository userRepository,
            PasswordHasher passwordHasher,
            JwtHelper jwtHelper)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _jwtHelper = jwtHelper;
        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request)
        {
            var existingUser = (await _userRepository.FindAsync(u => u.Email == request.Email))
                                .FirstOrDefault();

            if (existingUser != null)
                throw new Exception("User already exists");
            if (string.IsNullOrWhiteSpace(request.Password))
            {
                throw new Exception("Password is required");
            }

            var user = new User
            {
                Id = Guid.NewGuid(),
                Name = request.Name, // ✅ FIXED
                Email = request.Email,
                Password = _passwordHasher.HashPassword(request.Password),
                Role = UserRole.Customer
            };

            await _userRepository.AddAsync(user);
            await _userRepository.SaveChangesAsync();

            var token = _jwtHelper.GenerateToken(user);

            return new AuthResponseDto
            {
                Token = token,
                Email = user.Email,
                Role = user.Role.ToString()
            };
        }

        public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request)
        {
            var user = (await _userRepository.FindAsync(u => u.Email == request.Email))
                        .FirstOrDefault();

            if (user == null || !_passwordHasher.VerifyPassword(request.Password!, user.Password!))
                throw new Exception("Invalid credentials");

            var token = _jwtHelper.GenerateToken(user);

            return new AuthResponseDto
            {
                Token = token,
                Email = user.Email,
                Role = user.Role.ToString()
            };
        }
    }
}