using SysGym.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SysGym.Domain.Repositories
{
    public interface ISuscripcionRepository
    {
        Task<IEnumerable<Suscripcion>> GetSuscripcionesAsync();
        Task<Suscripcion?> GetSuscripcionByIdAsync(int id);
        Task<Suscripcion> AddSuscripcionAsync(Suscripcion suscripcion);
        Task<Suscripcion> UpdateSuscripcionAsync(Suscripcion suscripcion);
        Task<bool> DeleteSuscripcionAsync(int id);
    }
}
