using Microsoft.EntityFrameworkCore;
using StudentManagment.Domain.Entities;
using StudentManagment.Domain.InterFaces;
using StudentManagment.Infrastructure.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace StudentManagment.Infrastructure.Repository
{
    public class ClassRepository : IClassService
    {
        private readonly AppDbContext _context;

        public ClassRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Class>> GetAllAsync()
        {
            return await _context.Classes.ToListAsync();
        }

        public async Task<Class?> GetByIdAsync(int id)
        {
            return await _context.Classes.FindAsync(id);
        }

        public async Task AddAsync(Class @class)
        {
            await _context.Classes.AddAsync(@class);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Class @class)
        {
            _context.Classes.Update(@class);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var existingClass = await _context.Classes.FindAsync(id);
            if (existingClass != null)
            {
                _context.Classes.Remove(existingClass);
                await _context.SaveChangesAsync();
            }
        }
    }
}
