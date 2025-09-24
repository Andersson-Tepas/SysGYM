using SysGym.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SysGym.Domain.Repositories
{
    public interface IAccesoRepository
    {
        Task<IEnumerable<Acceso>> GetAccesosAsync();
        Task<Acceso?> GetAccesoByIdAsync(int id);
        Task<Acceso> AddAccesoAsync(Acceso acceso);
        Task<Acceso> UpdateAccesoAsync(Acceso acceso);
        Task<bool> DeleteAccesoAsync(int id);
    }
}
