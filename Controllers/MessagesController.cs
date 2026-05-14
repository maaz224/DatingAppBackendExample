using DatingBackend.Models;
using DatingBackend.Repository;
using Microsoft.AspNetCore.Mvc;

namespace DatingBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MessagesController : ControllerBase
    {
        private readonly IMessageRepository _messageRepository;

        public MessagesController(IMessageRepository messageRepository)
        {
            _messageRepository = messageRepository;
        }

        [HttpGet("conversation/{matchId}")]
        public async Task<ActionResult<IEnumerable<Messages>>> GetMessageByMatchId(int matchId)
        {
            try
            {
                var messages = await _messageRepository.GetAllMessagesByMatchAsync(matchId);
                return Ok(messages);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error retrieving messages: {ex.Message}");
            }
        }

        [HttpPost("send")]
        public async Task<ActionResult<Messages>> SendMessageAsync([FromBody] SendMessageDto messageDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var message = new Messages
                {
                    SenderId = messageDto.SenderId,
                    ReceiverId = messageDto.ReceiverId,
                    MatchId = messageDto.MatchId,
                    MessageContent = messageDto.MessageContent
                    // Id, SentAt, and IsRead are set in repository
                };

                var result = await _messageRepository.SendMessageAsync(message);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error sending message: {ex.Message}");
            }
        }

        [HttpPut("read/{messageId}")]
        public async Task<ActionResult<bool>> MarkMessageAsReadAsync(int messageId)
        {
            try
            {
                var result = await _messageRepository.MarkMessageAsReadAsync(messageId);
                if (result)
                    return Ok(true);
                else
                    return NotFound($"Message with ID {messageId} not found");
            }
            catch (Exception ex)
            {
                return BadRequest($"Error marking message as read: {ex.Message}");
            }
        }

        [HttpGet("unread-count/{userId}/{matchId}")]
        public async Task<ActionResult<int>> GetUnreadCountAsync(int userId, int matchId)
        {
            try
            {
                var count = await _messageRepository.GetUnreadCountAsync(userId, matchId);
                return Ok(count);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error getting unread count: {ex.Message}");
            }
        }

        [HttpGet("conversation/{user1Id}/{user2Id}/{matchId}")]
        public async Task<ActionResult<IEnumerable<Messages>>> GetConversationAsync(int user1Id, int user2Id, int matchId)
        {
            try
            {
                var messages = await _messageRepository.GetConversationAsync(user1Id, user2Id, matchId);
                return Ok(messages);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error retrieving conversation: {ex.Message}");
            }
        }

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<Messages>>> GetUserMessagesAsync(int userId)
        {
            try
            {
                var messages = await _messageRepository.GetUserMessagesAsync(userId);
                return Ok(messages);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error retrieving user messages: {ex.Message}");
            }
        }
    }
}