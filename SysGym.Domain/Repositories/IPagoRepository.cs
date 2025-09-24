using SysGym.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SysGym.Domain.Repositories
{
    public interface IPagoRepository
    {
        Task<IEnumerable<Pago>> GetPagosAsync();
        Task<Pago?> GetPagoByIdAsync(int id);
        Task<Pago> AddPagoAsync(Pago pago);
        Task<Pago> UpdatePagoAsync(Pago pago);
        Task<bool> DeletePagoAsync(int id);
    }
}
