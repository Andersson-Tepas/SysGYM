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
    public class PlanMembresiaRepository : IPlanMembresiaRepository
    {
        private readonly AppDBContext _context;

        public PlanMembresiaRepository(AppDBContext context)
        {
            _context = context;
        }

        public async Task<PlanMembresia> AddPlanAsync(PlanMembresia plan)
        {
            _context.PlanesMembresia.Add(plan);
            await _context.SaveChangesAsync();
            return plan;
        }

        public async Task<bool> DeletePlanAsync(int id)
        {
            var plan = await _context.PlanesMembresia.FindAsync(id);
            if (plan == null) return false;

            _context.PlanesMembresia.Remove(plan);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<PlanMembresia?> GetPlanByIdAsync(int id)
        {
            return await _context.PlanesMembresia.FindAsync(id);
        }

        public async Task<IEnumerable<PlanMembresia>> GetPlanesAsync()
        {
            return await _context.PlanesMembresia.ToListAsync();
        }

        public async Task<PlanMembresia> UpdatePlanAsync(PlanMembresia plan)
        {
            var existingPlan = await _context.PlanesMembresia.FindAsync(plan.IdPlan);
            if (existingPlan == null) return null;

            existingPlan.Nombre = plan.Nombre;
            existingPlan.DuracionDias = plan.DuracionDias;
            existingPlan.Precio = plan.Precio;
            existingPlan.Acceso24h = plan.Acceso24h;
            existingPlan.Estado = plan.Estado;

            await _context.SaveChangesAsync();
            return existingPlan;
        }
    }
}
