using StreamingWebAPI.Models.DTO.PlanDTOS;
using StreamingWebAPI.Models;
using System.Numerics;

namespace StreamingWebAPI.Repository.IRepository
{
    public interface IPlanRepository : IRepository<Plan>
    {
        Task<Plan> UpdatePlan(Plan obj);
    }
}
