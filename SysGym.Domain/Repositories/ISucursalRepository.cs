using SysGym.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SysGym.Domain.Repositories
{
    public interface ISucursalRepository
    {
        Task<IEnumerable<Sucursal>> GetSucursalesAsync();
        Task<Sucursal?> GetSucursalByIdAsync(int id);
        Task<Sucursal> AddSucursalAsync(Sucursal sucursal);
        Task<Sucursal> UpdateSucursalAsync(Sucursal sucursal);
        Task<bool> DeleteSucursalAsync(int id);
    }
}
