
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Crypto.Paddings;
using YallaTalk.Consts;
using YallaTalk.Contracts.Chat.Responses;
using YallaTalk.CustomResult;
using YallaTalk.Enums;
using YallaTalk.Models;
using YallaTalk.Persistence;

public interface IChatService
{
    Task<ChatContentResponse> GetChatContentAsync(string senderId, string receiverId, CancellationToken cancellationToken = default);
    Task<IEnumerable<ChatListUserResponse>> GetUserChatsAsync(string currentUserId, CancellationToken cancellationToken = default);
    Task<IEnumerable<UserResponse>> DiscoverNewUsersAsync(string currentUserId, CancellationToken cancellationToken = default);
}

public class ChatService : IChatService
{

    private readonly AppDbContext _context;
    private readonly ILogger<ChatService> _logger;

    public ChatService(AppDbContext context, ILogger<ChatService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<ChatContentResponse> GetChatContentAsync(string senderId, string receiverId, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Start Loading chat content between user ID: {SenderId} and user ID: {ReceiverId}", senderId, receiverId);

        var chatContent = new ChatContentResponse();

        bool isValidReceiver = await _context.Users.AnyAsync(u => u.Id == receiverId);
        if (!isValidReceiver)
        {
            _logger.LogWarning("Load chat content failed: Invalid receiver ID: {ReceiverId}", receiverId);
            return chatContent;
        }

        var chatId = await _context.Chats
            .Where(c => c.ChatMembers.Any(cm => cm.UserId == senderId)
                && c.ChatMembers.Any(cm => cm.UserId == receiverId))
            .Select(c => c.Id)
            .FirstOrDefaultAsync();

        chatContent.Receiver = await GetUserInformationAsync(receiverId, cancellationToken);


        if (chatId is not null)
        {
            await MarkMessagesAsReadAsync(chatId, senderId, receiverId, cancellationToken);
            
            chatContent.Messages = await GetMessagesAsync(chatId, senderId, cancellationToken);
        }


        return chatContent;
    }


    public async Task<IEnumerable<ChatListUserResponse>> GetUserChatsAsync(string currentUserId, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Retrieving user chats for user ID: {UserId}", currentUserId);

        var usersWithChats = await _context.ChatMembers
            .Where(cm => cm.UserId == currentUserId)
            .Join(_context.ChatMembers,
                cm1 => cm1.ChatId,
                cm2 => cm2.ChatId,
                (cm1, cm2) => new { CurrentUserMember = cm1, OtherUserMember = cm2 })
            .Where(x => x.OtherUserMember.UserId != currentUserId)
            .Join(_context.Users,
                x => x.OtherUserMember.UserId,
                user => user.Id,
                (x, user) => new { x.CurrentUserMember.ChatId, User = user })
            .GroupBy(x => new { x.User.Id, x.User.FirstName, x.User.LastName, x.User.ImageProfile, x.ChatId })
            .Select(g => new
            {
                UserId = g.Key.Id,
                FirstName = g.Key.FirstName,
                LastName = g.Key.LastName,
                ImageProfile = g.Key.ImageProfile,
                ChatId = g.Key.ChatId,
                LastMessage = _context.Messages
                    .Where(m => m.ChatId == g.Key.ChatId)
                    .OrderByDescending(m => m.DateSent)
                    .ThenByDescending(m => m.TimeSent)
                    .Select(m => new { m.Content, m.DateSent, m.TimeSent })
                    .First(),
                UnreadCount = _context.Messages
                    .Count(m => m.ChatId == g.Key.ChatId
                             && m.SenderId == g.Key.Id
                             && m.DeliveryStatus != MessageDeliveryStatus.Read)
            })
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var result = usersWithChats
            .Select(x => new
            {
                Response = new ChatListUserResponse
                {
                    Id = x.UserId,
                    FullName = $"{x.FirstName} {x.LastName}",
                    ImageProfileUrl = string.IsNullOrEmpty(x.ImageProfile)
                        ? null
                        : $"{ImageProfileSettings.StoredPath}/{x.ImageProfile}",
                    LastMessage = x.LastMessage.Content,
                    UnreadCount = x.UnreadCount
                },
                LastMessageTime = x.LastMessage.DateSent.ToDateTime(x.LastMessage.TimeSent)
            })
            .OrderByDescending(x => x.LastMessageTime)
            .ThenBy(x => x.Response.FullName)
            .Select(x => x.Response)
            .ToList();

        _logger.LogInformation("Retrieved {ChatCount} chats for user ID: {UserId}", result.Count, currentUserId);

        return result;
    }

    public async Task<IEnumerable<UserResponse>> DiscoverNewUsersAsync(string currentUserId, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Discovering new users for user ID: {UserId}", currentUserId);

        var usersWithoutChat = await (
            from user in _context.Users
            where user.Id != currentUserId
            where !_context.ChatMembers
                .Where(cm1 => cm1.UserId == currentUserId)
                .Join(_context.ChatMembers,
                    cm1 => cm1.ChatId,
                    cm2 => cm2.ChatId,
                    (cm1, cm2) => cm2.UserId)
                .Any(otherUserId => otherUserId == user.Id)
            orderby user.FirstName, user.LastName
            select new UserResponse
            {
                Id = user.Id,
                FullName = user.FirstName + " " + user.LastName,
                ImageProfileUrl = string.IsNullOrEmpty(user.ImageProfile)
                    ? null
                    : $"{ImageProfileSettings.StoredPath}/{user.ImageProfile}"
            })
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        _logger.LogInformation("Discovered {UserCount} new users for user ID: {UserId}", usersWithoutChat.Count(), currentUserId);

        return usersWithoutChat;
    }


    private async Task<IEnumerable<MessageResponse>> GetMessagesAsync(string chatId, string senderId, CancellationToken cancellationToken = default)
    {

        _logger.LogInformation("Retrieving messages for chat ID: {ChatId}", chatId);

        var messages = await _context.Messages
                                        .Where(m => m.ChatId == chatId)
                                        .OrderBy(m => m.DateSent)
                                        .ThenBy(m => m.TimeSent)
                                        .Select(m => new MessageResponse
                                        {
                                            Id = m.Id,
                                            SenderId = m.SenderId,
                                            Content = m.Content,
                                            TimeSent = m.TimeSent,
                                            IsMine = m.SenderId == senderId,
                                            Status = m.DeliveryStatus
                                        })
                                        .ToListAsync(cancellationToken);

        _logger.LogInformation("Retrieved {MessageCount} messages for chat ID: {ChatId}", messages.Count, chatId);

        return messages;
    }

    private async Task<UserResponse> GetUserInformationAsync(string userId, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Retrieving user information for user ID: {UserId}", userId);
        var user = await _context.Users
                                    .Where(u => u.Id == userId)
                                    .Select(u => new UserResponse
                                    {
                                        Id = u.Id,
                                        FullName = u.FirstName + " " + u.LastName,
                                        ImageProfileUrl = string.IsNullOrEmpty(u.ImageProfile) ? null : $"{ImageProfileSettings.StoredPath}/{u.ImageProfile}",
                                    })
                                    .FirstAsync(cancellationToken);

        _logger.LogInformation("User information retrieved successfully for user ID: {UserId} ", userId);

        return user;
    }

    private async Task MarkMessagesAsReadAsync(string chatId, string currentUserId, string senderId, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Marking messages as read in chat ID: {ChatId} from sender ID: {SenderId}", chatId, senderId);

        // Get all unread messages from the sender (not sent by current user)
        var unreadMessages = await _context.Messages
            .Where(m => m.ChatId == chatId 
                     && m.SenderId == senderId 
                     && m.DeliveryStatus != MessageDeliveryStatus.Read)
            .ToListAsync(cancellationToken);

        if (unreadMessages.Any())
        {
            // Mark all as read
            foreach (var message in unreadMessages)
            {
                message.DeliveryStatus = MessageDeliveryStatus.Read;
            }

            await _context.SaveChangesAsync(cancellationToken);
            
            _logger.LogInformation("Marked {Count} messages as read in chat ID: {ChatId}", unreadMessages.Count, chatId);
        }
        else
        {
            _logger.LogInformation("No unread messages to mark as read in chat ID: {ChatId}", chatId);
        }
    }





}

