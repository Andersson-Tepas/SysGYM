using SysGym.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SysGym.Domain.Repositories
{
    public interface ICongelacionRepository
    {
        Task<IEnumerable<Congelacion>> GetCongelacionesAsync();
        Task<Congelacion?> GetCongelacionByIdAsync(int id);
        Task<Congelacion> AddCongelacionAsync(Congelacion congelacion);
        Task<Congelacion> UpdateCongelacionAsync(Congelacion congelacion);
        Task<bool> DeleteCongelacionAsync(int id);
    }
}
