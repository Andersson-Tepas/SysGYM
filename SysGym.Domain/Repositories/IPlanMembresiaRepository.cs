using SysGym.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SysGym.Domain.Repositories
{
    public interface IPlanMembresiaRepository
    {
        Task<IEnumerable<PlanMembresia>> GetPlanesAsync();
        Task<PlanMembresia?> GetPlanByIdAsync(int id);
        Task<PlanMembresia> AddPlanAsync(PlanMembresia plan);
        Task<PlanMembresia> UpdatePlanAsync(PlanMembresia plan);
        Task<bool> DeletePlanAsync(int id);
    }
}
