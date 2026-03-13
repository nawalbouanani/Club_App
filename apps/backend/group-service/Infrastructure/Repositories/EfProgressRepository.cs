using Microsoft.EntityFrameworkCore;
using GroupService.Data;
using GroupService.Domain.Entities;
using GroupService.Domain.Interfaces;

namespace GroupService.Infrastructure.Repositories
{
    public class EfProgressRepository : IProgressRepository
    {
        private readonly AppDbContext _context;

        public EfProgressRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Progress?> GetByIdAsync(int groupId, string userId)
        {
            return await _context.Progress
                .FirstOrDefaultAsync(p => p.GroupId == groupId && p.UserId == userId);
        }

        public async Task<Progress> CreateAsync(Progress progress)
        {
            _context.Progress.Add(progress);
            await _context.SaveChangesAsync();
            return progress;
        }
    }
}