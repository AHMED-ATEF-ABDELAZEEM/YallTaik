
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
    Task<IEnumerable<ChatListUserResponse>> GetUserChatsAsync(string currentUserId, string? LastChatId, int pageSize = 15, CancellationToken cancellationToken = default);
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
            await MarkMessagesAsReadAsync(chatId,receiverId, cancellationToken);
            
            chatContent.Messages = await GetMessagesAsync(chatId, senderId, cancellationToken);
        }


        return chatContent;
    }


    public async Task<IEnumerable<ChatListUserResponse>> GetUserChatsAsync(string currentUserId,string? LastChatId,int pageSize = 20, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Retrieving user chats for user ID: {UserId}", currentUserId);

        var pageSizeCount = pageSize <= 0 || pageSize > 20 ? 20 : pageSize;


        var chatQuery = await BuildPagedChatQueryAsync(currentUserId,LastChatId, pageSizeCount, cancellationToken);


        var chatsId = await chatQuery.Select(c => c.Id).ToListAsync(cancellationToken);


        var unReadMessageDto = await GetUnreadMessagesAsync(currentUserId, chatsId, cancellationToken);


        var chatsDto = await GetChatsDtoAsync(chatQuery,currentUserId,cancellationToken);


        var result = BuildChatListResponse(chatsDto, unReadMessageDto);

        _logger.LogInformation("User chats retrieved successfully for user ID: {UserId}", currentUserId);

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
    private static IEnumerable<ChatListUserResponse> BuildChatListResponse(IEnumerable<ChatDto> chatsDto, IEnumerable<UnReadMessageDto> unreadMessages)
    {
        return chatsDto.Select(c => new ChatListUserResponse
        {
            Id = c.OtherUserId,
            FullName = c.OtherUserFullName,
            ImageProfileUrl = c.OtherUserImageProfile is null ? null : $"{ImageProfileSettings.StoredPath}/{c.OtherUserImageProfile}",
            LastMessage = c.LastMessageContent ?? string.Empty,
            UnreadCount = unreadMessages.FirstOrDefault(u => u.ChatId == c.chatId && u.SenderId == c.OtherUserId)?.UnreadCount ?? 0
        });
    }
    private async Task<List<UnReadMessageDto>> GetUnreadMessagesAsync(string userId, List<string> chatIds, CancellationToken cancellationToken)
    {
        return await _context.Messages
            .Where(m => chatIds.Contains(m.ChatId)
                && m.DeliveryStatus != MessageDeliveryStatus.Read
                && m.SenderId != userId
                && m.Chat!.ChatMembers.Any(cm =>
                    cm.UserId == userId &&
                    (cm.LastReadMessageId == null || m.Id > cm.LastReadMessageId)))
            .GroupBy(m => new { m.ChatId, m.SenderId })
            .Select(g => new UnReadMessageDto
            {
                ChatId = g.Key.ChatId,
                SenderId = g.Key.SenderId,
                UnreadCount = g.Count()
            })
            .ToListAsync(cancellationToken);
    }
    private async Task<List<ChatDto>> GetChatsDtoAsync(IQueryable<Chat> chatQuery, string currentUserId, CancellationToken cancellationToken)
    {
        return await chatQuery
            .SelectMany(c => c.ChatMembers!
                .Where(cm => cm.UserId != currentUserId)
                .Select(cm => new ChatDto
                {
                    chatId = c.Id,
                    LastMessageContent = c.LastMessage.Content,
                    OtherUserId = cm.User.Id,
                    OtherUserFullName = cm.User.FirstName + " " + cm.User.LastName,
                    OtherUserImageProfile = cm.User.ImageProfile,
                }))
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }
    private async Task<IQueryable<Chat>> BuildPagedChatQueryAsync(
    string currentUserId,
    string? lastChatId,
    int pageSize,
    CancellationToken cancellationToken)
    {
        var query = _context.ChatMembers
            .Where(cm => cm.UserId == currentUserId)
            .OrderByDescending(cm => cm.Chat!.LastMessageSentAt)
            .Select(cm => cm.Chat!)
            .AsQueryable();

        if (!string.IsNullOrEmpty(lastChatId))
        {
            var lastChatTime = await GetLastChatTimeAsync(lastChatId, cancellationToken);


            if (lastChatTime != default)
            {
                query = query.Where(c => c.LastMessageSentAt < lastChatTime);
            }
        }

        return query.Take(pageSize);
    }

    private async Task<DateTime?> GetLastChatTimeAsync(string lastChatId, CancellationToken cancellationToken)
    {
        return await _context.Chats
            .Where(c => c.Id == lastChatId)
            .Select(c => c.LastMessageSentAt)
            .FirstAsync(cancellationToken);
    }

    private async Task<IEnumerable<MessageResponse>> GetMessagesAsync(string chatId, string senderId, CancellationToken cancellationToken = default)
    {

        _logger.LogInformation("Retrieving messages for chat ID: {ChatId}", chatId);

        var messages = await _context.Messages
                                        .Where(m => m.ChatId == chatId)
                                        .OrderBy(m => m.SentAt)
                                        .Select(m => new MessageResponse
                                        {
                                            Id = m.Id,
                                            SenderId = m.SenderId,
                                            Content = m.Content,
                                            SentAt = m.SentAt,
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

    private async Task MarkMessagesAsReadAsync(string chatId, string messageSenderId, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(" Starting marking messages as read in chat ID: {ChatId} from sender ID: {SenderId}", chatId, messageSenderId);

        // Get all unread messages from the sender (not sent by current user)
        int unreadMessages = await _context.Messages
            .Where(m => m.ChatId == chatId
                     && m.SenderId == messageSenderId
                     && m.DeliveryStatus != MessageDeliveryStatus.Read)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(m => m.DeliveryStatus, MessageDeliveryStatus.Read),
                cancellationToken);

        if (unreadMessages > 0)
        {
            _logger.LogInformation("Marked {Count} messages as read in chat ID: {ChatId}", unreadMessages, chatId);
        }
        else
        {
            _logger.LogInformation("No unread messages to mark as read in chat ID: {ChatId}", chatId);
        }
    }





}


