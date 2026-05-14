using DatingBackend.Data;
using DatingBackend.DTOs;
using DatingBackend.Models;
using Microsoft.EntityFrameworkCore;

namespace DatingBackend.Repository
{
    public class MessagesRepository : IMessageRepository
    {
        private readonly AppDbContext _context;

        public MessagesRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Messages> SendMessageAsync(Messages message)
        {
            // Validate that the sender and receiver are actually in the match
            var match = await _context.Match
                .FirstOrDefaultAsync(m => m.Id == message.MatchId); // Changed to Id

            if (match == null)
                throw new ArgumentException("Match not found");

            // Validate that the sender and receiver are part of this match
            bool isValidPair = (match.User1Id == message.SenderId && match.User2Id == message.ReceiverId) ||
                              (match.User1Id == message.ReceiverId && match.User2Id == message.SenderId);

            if (!isValidPair)
                throw new ArgumentException("Sender and receiver are not matched together");

            // Validate users exist
            var sender = await _context.Users.FindAsync(message.SenderId);
            var receiver = await _context.Users.FindAsync(message.ReceiverId);

            if (sender == null || receiver == null)
                throw new ArgumentException("Sender or receiver not found");

            // Set message properties
            message.SentAt = DateTime.UtcNow;
            message.IsRead = false;

            await _context.Messages.AddAsync(message);
            await _context.SaveChangesAsync();

            // Load navigation properties for response
            await _context.Entry(message)
                .Reference(m => m.Sender)
                .LoadAsync();
            await _context.Entry(message)
                .Reference(m => m.Receiver)
                .LoadAsync();
            await _context.Entry(message)
                .Reference(m => m.Match)
                .LoadAsync();

            return message;
        }


        public async Task<bool> MarkMessageAsReadAsync(int messageId)
        {
            var message = await _context.Messages.FindAsync(messageId);
            if (message != null)
            {
                message.IsRead = true;
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<int> GetUnreadCountAsync(int userId, int matchId)
        {
            return await _context.Messages
                .CountAsync(m => m.MatchId == matchId &&
                                m.ReceiverId == userId &&
                                !m.IsRead);
        }

        public async Task<IEnumerable<MessageResponseDto>> GetAllMessagesByMatchAsync(int matchId)
        {
            return await _context.Messages
                .Where(m => m.MatchId == matchId)
                .OrderBy(m => m.SentAt)
                .Select(m => new MessageResponseDto
                {
                    Id = m.Id,
                    SenderId = m.SenderId,
                    ReceiverId = m.ReceiverId,
                    MatchId = m.MatchId,
                    MessageContent = m.MessageContent,
                    SentAt = m.SentAt,
                    IsRead = m.IsRead,
                    SenderName = m.Sender.FirstName + " " + m.Sender.LastName,
                    SenderImage = m.Sender.ImagePath,
                    ReceiverName = m.Receiver.FirstName + " " + m.Receiver.LastName
                })
                .ToListAsync();
        }
        public async Task<IEnumerable<MessageResponseDto>> GetConversationAsync(int user1Id, int user2Id, int matchId)
        {
            return await _context.Messages
                .Where(m => m.MatchId == matchId &&
                           ((m.SenderId == user1Id && m.ReceiverId == user2Id) ||
                            (m.SenderId == user2Id && m.ReceiverId == user1Id)))
                .OrderBy(m => m.SentAt)
                .Select(m => new MessageResponseDto
                {
                    Id = m.Id,
                    SenderId = m.SenderId,
                    ReceiverId = m.ReceiverId,
                    MatchId = m.MatchId,
                    MessageContent = m.MessageContent,
                    SentAt = m.SentAt,
                    IsRead = m.IsRead,
                    SenderName = m.Sender.FirstName + " " + m.Sender.LastName,
                    SenderImage = m.Sender.ImagePath,
                    ReceiverName = m.Receiver.FirstName + " " + m.Receiver.LastName,
                    IsFromCurrentUser = m.SenderId == user1Id
                })
                .ToListAsync();
        }

        // Additional method to get messages for a specific user this is really outdated needs to be cleaned up and removed get conversationasync is working fine
        public async Task<IEnumerable<Messages>> GetUserMessagesAsync(int userId)
        {
            return await _context.Messages
                .Where(m => m.SenderId == userId || m.ReceiverId == userId)
                .Include(m => m.Sender)
                .Include(m => m.Receiver)
                .Include(m => m.Match)
                .OrderByDescending(m => m.SentAt)
                .ToListAsync();
        }
    }
}