using DatingBackend.DTOs;
using DatingBackend.Models;

namespace DatingBackend.Repository
{
    public interface IMessageRepository
    {
        Task<Messages> SendMessageAsync(Messages message);
        Task<IEnumerable<MessageResponseDto>> GetAllMessagesByMatchAsync(int matchId);
        Task<bool> MarkMessageAsReadAsync(int messageId);
        Task<int> GetUnreadCountAsync(int userId, int matchId);
        Task<IEnumerable<MessageResponseDto>> GetConversationAsync(int user1Id, int user2Id, int matchId);
        Task<IEnumerable<Messages>> GetUserMessagesAsync(int userId);
    }
}