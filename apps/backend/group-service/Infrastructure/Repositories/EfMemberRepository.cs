using Microsoft.EntityFrameworkCore;
using GroupService.Data;
using GroupService.Domain.Entities;
using GroupService.Domain.Interfaces;

namespace GroupService.Infrastructure.Repositories
{
    public class EfMemberRepository : IMemberRepository
    {
        private readonly AppDbContext _context;

        public EfMemberRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Member?> GetByIdAsync(int groupId, int memberId)
        {
            return await _context.Members
                .FirstOrDefaultAsync(m => m.GroupId == groupId && m.Id == memberId);
        }

        public async Task<IEnumerable<Member>> GetByGroupAsync(int groupId)
        {
            return await _context.Members
                .Where(m => m.GroupId == groupId)
                .ToListAsync();
        }

        public async Task<Member> CreateAsync(Member member)
        {
            _context.Members.Add(member);
            await _context.SaveChangesAsync();
            return member;
        }

        public async Task<Member> UpdateAsync(Member member)
        {
            _context.Members.Update(member);
            await _context.SaveChangesAsync();
            return member;
        }

        public async Task DeleteAsync(int groupId, int memberId)
        {
            var member = await _context.Members
                .FirstOrDefaultAsync(m => m.GroupId == groupId && m.Id == memberId);
            if (member != null)
            {
                _context.Members.Remove(member);
                await _context.SaveChangesAsync();
            }
        }
    }
}