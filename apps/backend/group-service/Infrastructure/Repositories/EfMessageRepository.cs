using Microsoft.EntityFrameworkCore;
using GroupService.Data;
using GroupService.Domain.Entities;
using GroupService.Domain.Interfaces;

namespace GroupService.Infrastructure.Repositories
{
    public class EfMessageRepository : IMessageRepository
    {
        private readonly AppDbContext _context;

        public EfMessageRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Message?> GetByIdAsync(int groupId, int messageId)
        {
            return await _context.Messages
                .FirstOrDefaultAsync(m => m.GroupId == groupId && m.Id == messageId);
        }

        public async Task<IEnumerable<Message>> GetByGroupAsync(int groupId)
        {
            return await _context.Messages
                .Where(m => m.GroupId == groupId)
                .ToListAsync();
        }

        public async Task<Message> CreateAsync(Message message)
        {
            _context.Messages.Add(message);
            await _context.SaveChangesAsync();
            return message;
        }

        public async Task<Message> UpdateAsync(Message message)
        {
            _context.Messages.Update(message);
            await _context.SaveChangesAsync();
            return message;
        }

        public async Task DeleteAsync(int groupId, int messageId)
        {
            var message = await _context.Messages
                .FirstOrDefaultAsync(m => m.GroupId == groupId && m.Id == messageId);
            if (message != null)
            {
                _context.Messages.Remove(message);
                await _context.SaveChangesAsync();
            }
        }
    }
}