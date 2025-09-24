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
    public class SuscripcionRepository : ISuscripcionRepository
    {
        private readonly AppDBContext _context;

        public SuscripcionRepository(AppDBContext context)
        {
            _context = context;
        }

        public async Task<Suscripcion> AddSuscripcionAsync(Suscripcion suscripcion)
        {
            _context.Suscripciones.Add(suscripcion);
            await _context.SaveChangesAsync();
            return suscripcion;
        }

        public async Task<bool> DeleteSuscripcionAsync(int id)
        {
            var suscripcion = await _context.Suscripciones.FindAsync(id);
            if (suscripcion == null) return false;

            _context.Suscripciones.Remove(suscripcion);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<Suscripcion?> GetSuscripcionByIdAsync(int id)
        {
            return await _context.Suscripciones
                .Include(s => s.Usuario)
                .Include(s => s.PlanMembresia)
                .Include(s => s.Cliente)
                .Include(s => s.Pagos)
                .Include(s => s.Congelaciones)
                .FirstOrDefaultAsync(s => s.IdSuscripcion == id);
        }

        public async Task<IEnumerable<Suscripcion>> GetSuscripcionesAsync()
        {
            return await _context.Suscripciones
                .Include(s => s.Usuario)
                .Include(s => s.PlanMembresia)
                .Include(s => s.Cliente)
                .Include(s => s.Pagos)
                .Include(s => s.Congelaciones)
                .ToListAsync();
        }

        public async Task<Suscripcion> UpdateSuscripcionAsync(Suscripcion suscripcion)
        {
            var existing = await _context.Suscripciones.FindAsync(suscripcion.IdSuscripcion);
            if (existing == null) return null;

            existing.IdUsuario = suscripcion.IdUsuario;
            existing.IdPlan = suscripcion.IdPlan;
            existing.IdCliente = suscripcion.IdCliente;
            existing.FechaInicio = suscripcion.FechaInicio;
            existing.FechaFin = suscripcion.FechaFin;
            existing.Estado = suscripcion.Estado;
            existing.Renovar = suscripcion.Renovar;

            await _context.SaveChangesAsync();
            return existing;
        }
    }
}
