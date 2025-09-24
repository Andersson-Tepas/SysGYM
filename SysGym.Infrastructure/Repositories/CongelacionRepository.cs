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
    public class CongelacionRepository : ICongelacionRepository
    {
        private readonly AppDBContext _context;

        public CongelacionRepository(AppDBContext context)
        {
            _context = context;
        }

        public async Task<Congelacion> AddCongelacionAsync(Congelacion congelacion)
        {
            _context.Congelaciones.Add(congelacion);
            await _context.SaveChangesAsync();
            return congelacion;
        }

        public async Task<bool> DeleteCongelacionAsync(int id)
        {
            var congelacion = await _context.Congelaciones.FindAsync(id);
            if (congelacion == null) return false;

            _context.Congelaciones.Remove(congelacion);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<Congelacion?> GetCongelacionByIdAsync(int id)
        {
            return await _context.Congelaciones
                .Include(c => c.Suscripcion)
                .FirstOrDefaultAsync(c => c.IdCongelacion == id);
        }

        public async Task<IEnumerable<Congelacion>> GetCongelacionesAsync()
        {
            return await _context.Congelaciones
                .Include(c => c.Suscripcion)
                .ToListAsync();
        }

        public async Task<Congelacion> UpdateCongelacionAsync(Congelacion congelacion)
        {
            var existing = await _context.Congelaciones.FindAsync(congelacion.IdCongelacion);
            if (existing == null) return null;

            existing.IdSuscripcion = congelacion.IdSuscripcion;
            existing.FechaInicio = congelacion.FechaInicio;
            existing.FechaFin = congelacion.FechaFin;
            existing.Estado = congelacion.Estado;

            await _context.SaveChangesAsync();
            return existing;
        }
    }
}
