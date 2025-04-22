using StreamingWebAPI.Data;
using StreamingWebAPI.Models;
using StreamingWebAPI.Repository.IRepository;

namespace StreamingWebAPI.Repository
{
    public class PlanRepository : Repository<Plan>, IPlanRepository
    {
        private readonly ApplicationDbContext _context;
        public PlanRepository(ApplicationDbContext db) : base(db)
        {
            _context = db;
        }

        public async Task<Plan> UpdatePlan(Plan obj)
        {
            var updatedObj = _context.Plans.Update(obj);
            await _context.SaveChangesAsync();

            return updatedObj.Entity;
        }
    }
}
