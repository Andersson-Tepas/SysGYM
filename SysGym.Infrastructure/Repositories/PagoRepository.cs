using Microsoft.EntityFrameworkCore;
using SysGym.Domain.Entities;
using SysGym.Domain.Repositories;
using SysGym.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SysGym.Infrastructure.Repositories
{
    public class PagoRepository : IPagoRepository
    {
        private readonly AppDBContext _context;

        public PagoRepository(AppDBContext context)
        {
            _context = context;
        }

        public async Task<Pago> AddPagoAsync(Pago pago)
        {
            _context.Pagos.Add(pago);
            await _context.SaveChangesAsync();
            return pago;
        }

        public async Task<bool> DeletePagoAsync(int id)
        {
            var pago = await _context.Pagos.FindAsync(id);
            if (pago == null) return false;

            _context.Pagos.Remove(pago);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<Pago?> GetPagoByIdAsync(int id)
        {
            return await _context.Pagos
                .Include(p => p.Suscripcion)
                .FirstOrDefaultAsync(p => p.IdPago == id);
        }

        public async Task<IEnumerable<Pago>> GetPagosAsync()
        {
            return await _context.Pagos
                .Include(p => p.Suscripcion)
                .ToListAsync();
        }

        public async Task<Pago> UpdatePagoAsync(Pago pago)
        {
            var existing = await _context.Pagos.FindAsync(pago.IdPago);
            if (existing == null) return null;

            existing.IdSuscripcion = pago.IdSuscripcion;
            existing.Monto = pago.Monto;
            existing.MetodoPago = pago.MetodoPago;
            existing.Referencia = pago.Referencia;
            existing.FechaPago = pago.FechaPago;
            existing.Estado = pago.Estado;

            await _context.SaveChangesAsync();
            return existing;
        }
    }
}
