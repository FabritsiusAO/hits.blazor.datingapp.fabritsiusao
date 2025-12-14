using hits.blazor.datingapp.fabritsiusao.Models;

namespace hits.blazor.datingapp.fabritsiusao.Services
{
    public class MessageService
    {
        private readonly DatabaseService _databaseService;
        private readonly ILogger<MessageService> _logger;

        public MessageService(DatabaseService databaseService, ILogger<MessageService> logger)
        {
            _databaseService = databaseService;
            _logger = logger;
        }

        public async Task<Message> SendMessageAsync(Message message)
        {
            try
            {
                return await _databaseService.AddMessageAsync(message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending message");
                throw;
            }
        }

        public async Task<List<Message>> GetConversationAsync(Guid user1Id, Guid user2Id)
        {
            try
            {
                return await _databaseService.GetMessagesBetweenUsersAsync(user1Id, user2Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting conversation between {user1Id} and {user2Id}");
                return new List<Message>();
            }
        }

        public async Task<List<Guid>> GetChatPartnersAsync(Guid userId)
        {
            try
            {
                return await _databaseService.GetConversationPartnersAsync(userId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting chat partners for user {userId}");
                return new List<Guid>();
            }
        }

        public async Task MarkAsReadAsync(Guid userId, Guid partnerId)
        {
            try
            {
                await _databaseService.MarkMessagesAsReadAsync(userId, partnerId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error marking messages as read for user {userId} from partner {partnerId}");
            }
        }

        public async Task UpdateLastSeen(Guid userId)
        {
            await Task.CompletedTask;
        }

        public async Task<int> GetUnreadCountAsync(Guid userId, Guid partnerId)
        {
            try
            {
                var messages = await _databaseService.GetMessagesBetweenUsersAsync(userId, partnerId);
                return messages.Count(m => m.ReceiverId == userId && !m.IsRead);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting unread count for user {userId}");
                return 0;
            }
        }

        public async Task<List<ConversationInfo>> GetConversationsAsync(Guid userId)
        {
            var conversations = new List<ConversationInfo>();
            
            try
            {
                var partners = await GetChatPartnersAsync(userId);
                
                foreach (var partnerId in partners)
                {
                    var messages = await GetConversationAsync(userId, partnerId);
                    var lastMessage = messages.LastOrDefault();
                    var unreadCount = await GetUnreadCountAsync(userId, partnerId);
                    
                    conversations.Add(new ConversationInfo
                    {
                        PartnerId = partnerId,
                        LastMessage = lastMessage,
                        UnreadCount = unreadCount,
                        LastActivity = lastMessage?.SentAt ?? DateTime.MinValue
                    });
                }
                
                return conversations.OrderByDescending(c => c.LastActivity).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting conversations for user {userId}");
                return conversations;
            }
        }
    }

    public class ConversationInfo
    {
        public Guid PartnerId { get; set; }
        public Message? LastMessage { get; set; }
        public int UnreadCount { get; set; }
        public DateTime LastActivity { get; set; }
    }
}