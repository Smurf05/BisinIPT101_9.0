using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Bisin.Domain.Entities;
using Bisin.Framework.Data;
using Bisin.Framework.Interfaces;

namespace Bisin.Framework.Repositories
{
    public class MotorcycleRepository : IMotorcycleRepository
    {
        private readonly BisinDbContext _db;
        public MotorcycleRepository(BisinDbContext db) => _db = db;

        public async Task AddAsync(Motorcycle entity)
        {
            _db.Motorcycles.Add(entity);
            await _db.SaveChangesAsync();
        }
        public async Task DeleteAsync(Motorcycle entity)
        {
            if (_db.Entry(entity).State == EntityState.Detached)
            {
                _db.Motorcycles.Attach(entity);
                await _db.SaveChangesAsync();
            }
            _db.Motorcycles.Remove(entity);
            await _db.SaveChangesAsync();
        }

        public async Task<IEnumerable<Motorcycle>> GetAllAsync()
        {
            return await _db.Motorcycles.AsNoTracking().ToListAsync();
        }

        public async Task<Motorcycle?> GetAsync(int id)
        {
            return await _db.Motorcycles.FindAsync(id);
        }

        public async Task UpdateAsync(Motorcycle entity)
        {
            _db.Motorcycles.Update(entity);
            await _db.SaveChangesAsync();
        }

        public async Task<IEnumerable<Motorcycle>> SearchAsync(string? query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return await GetAllAsync();

            query = query.Trim().ToLowerInvariant();

            return await _db.Motorcycles
                .Where(m =>
                    m.Brand.ToLower().Contains(query) ||
                    m.Model.ToLower().Contains(query) ||
                    m.Color.ToLower().Contains(query) ||
                    m.EngineNumber.ToLower().Contains(query) ||
                    m.ChassisNumber.ToLower().Contains(query)
                )
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
