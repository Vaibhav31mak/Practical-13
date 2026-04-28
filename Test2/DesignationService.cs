using System.Collections.Generic;
using System.Data.Entity;
using System.Threading.Tasks;
using Test2.Models;

// Please read comments for better understanding of what should be ideally done in a real-world application for
// better performance, security, and maintainability and why have I used certain practices.
namespace Test2.Services
{
    // Used async await for better performance and to avoid blocking the main thread,
    // especially in web applications when concurrency situations arise.
    public class DesignationService
    {
        private readonly AppDbContext _context = new AppDbContext();

        public async Task<List<Designation>> GetAllAsync() => await _context.Designations.ToListAsync();

        public async Task<Designation> GetByIdAsync(int id) => await _context.Designations.FindAsync(id);

        public async Task SaveAsync(Designation designation)
        {
            if (designation.Id == 0)
            {
                _context.Designations.Add(designation);
            }
            else
            {
                _context.Designations.Attach(designation);
                _context.Entry(designation).State = EntityState.Modified;
            }
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _context.Designations.FindAsync(id);
            if (existing == null) return false;

            _context.Designations.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }

    }
}