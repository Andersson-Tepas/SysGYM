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
    public class AccesoRepository : IAccesoRepository
    {
        private readonly AppDBContext _context;

        public AccesoRepository(AppDBContext context)
        {
            _context = context;
        }

        public async Task<Acceso> AddAccesoAsync(Acceso acceso)
        {
            _context.Accesos.Add(acceso);
            await _context.SaveChangesAsync();
            return acceso;
        }

        public async Task<bool> DeleteAccesoAsync(int id)
        {
            var acceso = await _context.Accesos.FindAsync(id);
            if (acceso == null) return false;

            _context.Accesos.Remove(acceso);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<Acceso?> GetAccesoByIdAsync(int id)
        {
            return await _context.Accesos
                .Include(a => a.Cliente)
                .Include(a => a.Sucursal)
                .FirstOrDefaultAsync(a => a.IdAcceso == id);
        }

        public async Task<IEnumerable<Acceso>> GetAccesosAsync()
        {
            return await _context.Accesos
                .Include(a => a.Cliente)
                .Include(a => a.Sucursal)
                .ToListAsync();
        }

        public async Task<Acceso> UpdateAccesoAsync(Acceso acceso)
        {
            var existing = await _context.Accesos.FindAsync(acceso.IdAcceso);
            if (existing == null) return null;

            existing.IdCliente = acceso.IdCliente;
            existing.IdSucursal = acceso.IdSucursal;
            existing.FechaEntrada = acceso.FechaEntrada;
            existing.FechaSalida = acceso.FechaSalida;
            existing.Fuente = acceso.Fuente;
            existing.Estado = acceso.Estado;

            await _context.SaveChangesAsync();
            return existing;
        }
    }
}
