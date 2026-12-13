using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymManagment.DAL.Repository.Interface;
using GymManagment.DAL.Models;
using GymManagment.DAL.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace GymManagment.DAL.Repository.Class
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext dbContext;
        public PlanRepository(GymDbContext gymDbContext)
        {
            dbContext = gymDbContext;
        }
        public async Task<int> AddAsync(Plan plan, CancellationToken ct = default)
        {
            dbContext.Plans.Add(plan);
            return await dbContext.SaveChangesAsync(ct);
        }
        public Task<int> DeleteAsync(Plan plan, CancellationToken ct = default)
        {
            dbContext.Plans.Remove(plan);
            return dbContext.SaveChangesAsync(ct);
        }
        public async Task<IEnumerable<Plan>> GetAllPlansAsync(bool tracking = false, CancellationToken ct = default)
        {
            if (tracking)
            {
                return await dbContext.Plans.ToListAsync(ct);
            }
            else
            {
                return await dbContext.Plans.AsNoTracking().ToListAsync(ct);
            }
        }

        public async Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default)
        {
            return await dbContext.Plans.FindAsync(new object[] { id }, ct);
        }
        public async Task<int> UpdateAsync(Plan plan, CancellationToken ct = default)
        {
            dbContext.Plans.Update(plan);
            return await dbContext.SaveChangesAsync(ct);
        }
    }
}
