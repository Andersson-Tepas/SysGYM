using SysGym.Domain.Entities;
using SysGym.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SysGym.Application.Services
{
    public class RolServices
    {
        private readonly IRolRepository _repository;

        public RolServices(IRolRepository repository)
        {
            _repository = repository;
        }

        // Obtener rol por Id (solo activos)
        public async Task<Rol?> ObtenerRolPorIdAsync(int id)
        {
            if (id <= 0) return null;

            var rol = await _repository.GetRolByIdAsync(id);
            if (rol != null && rol.Estado)
                return rol;
            return null;
        }

        // Modificar un rol
        public async Task<string> ModificarRolAsync(Rol rol)
        {
            var existente = await _repository.GetRolByIdAsync(rol.IdRol);
            if (existente == null)
                return "Error: Rol no encontrado o inactivo";

            existente.Nombre = rol.Nombre;
            existente.Estado = rol.Estado; // permitir cambiar estado

            await _repository.UpdateRolAsync(existente);
            return "Rol modificado correctamente";
        }

        // Obtener solo roles activos
        public async Task<IEnumerable<Rol>> ObtenerRolesActivosAsync()
        {
            var roles = await _repository.GetRolesAsync();
            return roles.Where(r => r.Estado);
        }

        // Agregar rol con validaciones
        public async Task<string> AgregarRolAsync(Rol nuevoRol)
        {
            try
            {
                var roles = await _repository.GetRolesAsync();

                if (roles.Any(r => r.Nombre.ToLower() == nuevoRol.Nombre.ToLower()))
                    return "Error: Ya existe un rol con el mismo nombre";

                nuevoRol.Estado = true;
                var insertado = await _repository.AddRolAsync(nuevoRol);

                if (insertado == null || insertado.IdRol <= 0)
                    return "Error: No se pudo insertar el rol";

                return "Rol agregado correctamente";
            }
            catch (Exception ex)
            {
                return $"Error de servidor: {ex.Message}";
            }
        }
    }
}
