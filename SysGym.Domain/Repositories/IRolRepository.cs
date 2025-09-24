using SysGym.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SysGym.Domain.Repositories
{
    public interface IRolRepository
    {
        Task<IEnumerable<Rol>> GetRolesAsync();
        Task<Rol?> GetRolByIdAsync(int id);
        Task<Rol> AddRolAsync(Rol rol);
        Task<Rol> UpdateRolAsync(Rol rol);
        Task<bool> DeleteRolAsync(int id);
    }
}
