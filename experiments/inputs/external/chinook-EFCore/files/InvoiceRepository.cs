using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Chinook.DataEF;
using Chinook.Domain.Entities;
using Chinook.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Chinook.DataEFCore.Repositories
{
    /// <summary>
    /// The invoice repository.
    /// </summary>
    public class InvoiceRepository : IInvoiceRepository
    {
        /// <summary>
        /// The _context.
        /// </summary>
        private readonly ChinookContext _context;

        public InvoiceRepository(ChinookContext context)
        {
            _context = context;
        }

        public void Dispose() => _context.Dispose();

        // public List<Invoice> GetAll() =>
        //     _context.Invoices.ToListAsync();

        public async Task<List<Invoice>> GetAll()
        {
            var invoices = _context.Invoices;
            return await invoices.AsNoTrackingWithIdentityResolution().ToListAsync();
        }

        public async Task<Invoice> GetById(int id) =>
            await _context.Invoices.FindAsync(id);

        public async Task<List<Invoice>> GetByEmployeeId(int id) =>
            await _context.Invoices.Where(i => _context.Customers.Any(c => c.Id == i.CustomerId && c.SupportRepId == 5)).AsNoTrackingWithIdentityResolution().ToListAsync();

        public async Task<List<Invoice>> GetByCustomerId(int id) =>
            await _context.Invoices.Where(i => i.CustomerId == id).AsNoTrackingWithIdentityResolution().ToListAsync();
    }
}
