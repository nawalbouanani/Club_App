using Microsoft.EntityFrameworkCore;
using GroupService.Data;
using GroupService.Domain.Entities;
using GroupService.Domain.Interfaces;

namespace GroupService.Infrastructure.Repositories
{
    public class EfGoalRepository : IGoalRepository
    {
        private readonly AppDbContext _context;

        public EfGoalRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Goal?> GetByIdAsync(int groupId, int goalId)
        {
            return await _context.Goals
                .FirstOrDefaultAsync(g => g.GroupId == groupId && g.Id == goalId);
        }

        public async Task<IEnumerable<Goal>> GetByGroupAsync(int groupId)
        {
            return await _context.Goals
                .Where(g => g.GroupId == groupId)
                .ToListAsync();
        }

        public async Task<Goal> CreateAsync(Goal goal)
        {
            _context.Goals.Add(goal);
            await _context.SaveChangesAsync();
            return goal;
        }

        public async Task<Goal> UpdateAsync(Goal goal)
        {
            _context.Goals.Update(goal);
            await _context.SaveChangesAsync();
            return goal;
        }
    }
}