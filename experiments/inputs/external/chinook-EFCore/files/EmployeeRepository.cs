using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Chinook.DataEF;
using Chinook.Domain.Repositories;
using Chinook.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Chinook.DataEFCore.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly ChinookContext _context;

        public EmployeeRepository(ChinookContext context)
        {
            _context = context;
        }

        public void Dispose() => _context.Dispose();

        public async Task<List<Employee>> GetAll() =>
            await _context.Employees.AsNoTrackingWithIdentityResolution().ToListAsync();

        public async Task<Employee> GetById(int id) =>
            await _context.Employees.FindAsync(id);

        public async Task<Employee> GetReportsTo(int id) =>
            await _context.Employees.FindAsync(id);

        public async Task<List<Employee>> GetDirectReports(int id) =>
            await _context.Employees.Where(e => e.ReportsTo == id).AsNoTrackingWithIdentityResolution().ToListAsync();
    }
}
