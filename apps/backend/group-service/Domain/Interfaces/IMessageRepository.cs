using GroupService.Domain.Entities;

namespace GroupService.Domain.Interfaces
{
    public interface IMessageRepository
    {
        Task<Message?> GetByIdAsync(int groupId, int messageId);
        Task<IEnumerable<Message>> GetByGroupAsync(int groupId);
        Task<Message> CreateAsync(Message message);
        Task<Message> UpdateAsync(Message message);
        Task DeleteAsync(int groupId, int messageId);
    }
}