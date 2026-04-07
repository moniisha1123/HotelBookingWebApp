using HotelBooking.Data;
using HotelBooking.Interfaces;
using HotelBooking.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace HotelBooking.Repositories
{
    public class HotelRepository : IHotelRepository
    {
        private readonly ApplicationDbContext _context;

        public HotelRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // ✅ CREATE
        public async Task AddAsync(Hotel entity)
        {
            await _context.Hotels.AddAsync(entity);
        }

        // ✅ DELETE
        public void Delete(Hotel entity)
        {
            _context.Hotels.Remove(entity);
        }

        // ✅ FILTER / PREDICATE
        public async Task<IEnumerable<Hotel>> FindAsync(Expression<Func<Hotel, bool>> predicate)
        {
            return await _context.Hotels
                .Where(predicate)
                .ToListAsync();
        }

        // ✅ GET ALL
        public async Task<IEnumerable<Hotel>> GetAllAsync()
        {
            return await _context.Hotels
                .AsNoTracking() // 🔥 performance optimization
                .ToListAsync();
        }

        // ✅ GET BY ID
        public async Task<Hotel> GetByIdAsync(Guid id)
        {
            return await _context.Hotels
                .Include(h => h.Rooms) // optional but useful
                .FirstOrDefaultAsync(h => h.Id == id);
        }

        // ✅ UPDATE
        public void Update(Hotel entity)
        {
            _context.Hotels.Update(entity);
        }

        // ✅ SAVE
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        // ✅ SEARCH (Already good, just slightly improved)
        public async Task<IEnumerable<Hotel>> SearchHotelsAsync(
            string location,
            decimal? minPrice,
            decimal? maxPrice)
        {
            var query = _context.Hotels
                .Include(h => h.Rooms)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(location))
            {
                location = location.ToLower();
                query = query.Where(h => h.Location.ToLower().Contains(location));
            }

            if (minPrice.HasValue)
            {
                query = query.Where(h => h.Rooms.Any(r => r.Price >= minPrice.Value));
            }

            if (maxPrice.HasValue)
            {
                query = query.Where(h => h.Rooms.Any(r => r.Price <= maxPrice.Value));
            }

            return await query
                .AsNoTracking() // 🔥 important
                .ToListAsync();
        }
    }
}