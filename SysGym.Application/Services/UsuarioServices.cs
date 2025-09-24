using SysGym.Domain.Entities;
using SysGym.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SysGym.Application.Services
{
    public class UsuarioServices
    {
        private readonly IUsuarioRepository _repository;

        public UsuarioServices(IUsuarioRepository repository)
        {
            _repository = repository;
        }

        // Obtener usuario por Id (solo activos)
        public async Task<Usuario?> ObtenerUsuarioPorIdAsync(int id)
        {
            if (id <= 0) return null;

            var usuario = await _repository.GetUsuarioByIdAsync(id);
            if (usuario != null && usuario.Estado && usuario.Activo)
                return usuario;
            return null;
        }

        // Modificar un usuario
        public async Task<string> ModificarUsuarioAsync(Usuario usuario)
        {
            var existente = await _repository.GetUsuarioByIdAsync(usuario.IdUsuario);
            if (existente == null)
                return "Error: Usuario no encontrado o inactivo";

            existente.Nombre = usuario.Nombre;
            existente.CorreoE = usuario.CorreoE;
            existente.Contrasenia = usuario.Contrasenia;
            existente.IdRol = usuario.IdRol;
            existente.Activo = usuario.Activo;
            existente.Estado = usuario.Estado;

            await _repository.UpdateUsuarioAsync(existente);
            return "Usuario modificado correctamente";
        }

        // Obtener solo usuarios activos
        public async Task<IEnumerable<Usuario>> ObtenerUsuariosActivosAsync()
        {
            var usuarios = await _repository.GetUsuariosAsync();
            return usuarios.Where(u => u.Estado && u.Activo);
        }

        // Agregar usuario con validaciones
        public async Task<string> AgregarUsuarioAsync(Usuario nuevoUsuario)
        {
            try
            {
                var usuarios = await _repository.GetUsuariosAsync();

                if (usuarios.Any(u => u.CorreoE.ToLower() == nuevoUsuario.CorreoE.ToLower()))
                    return "Error: Ya existe un usuario con el mismo correo";

                nuevoUsuario.Estado = true;
                nuevoUsuario.Activo = true;
                var insertado = await _repository.AddUsuarioAsync(nuevoUsuario);

                if (insertado == null || insertado.IdUsuario <= 0)
                    return "Error: No se pudo insertar el usuario";

                return "Usuario agregado correctamente";
            }
            catch (Exception ex)
            {
                return $"Error de servidor: {ex.Message}";
            }
        }
    }
}
