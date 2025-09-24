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
    public class RolRepository : IRolRepository
    {
        private readonly AppDBContext _context;

        public RolRepository(AppDBContext context)
        {
            _context = context;
        }

        public async Task<Rol> AddRolAsync(Rol rol)
        {
            _context.Roles.Add(rol);
            await _context.SaveChangesAsync();
            return rol;
        }

        public async Task<bool> DeleteRolAsync(int id)
        {
            var rol = await _context.Roles.FindAsync(id);
            if (rol == null) return false;

            _context.Roles.Remove(rol);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<Rol?> GetRolByIdAsync(int id)
        {
            return await _context.Roles.FindAsync(id);
        }

        public async Task<IEnumerable<Rol>> GetRolesAsync()
        {
            return await _context.Roles.ToListAsync();
        }

        public async Task<Rol> UpdateRolAsync(Rol rol)
        {
            var existingRol = await _context.Roles.FindAsync(rol.IdRol);
            if (existingRol == null) return null;

            existingRol.Nombre = rol.Nombre;
            existingRol.Estado = rol.Estado;

            await _context.SaveChangesAsync();
            return existingRol;
        }
    }
}
