
using Microsoft.EntityFrameworkCore;
using YallaTalk.Consts;
using YallaTalk.Contracts.Chat.Responses;
using YallaTalk.CustomResult;
using YallaTalk.Enums;
using YallaTalk.Models;
using YallaTalk.Persistence;

public interface IChatService
{
    Task<ChatContentResponse> GetChatContentAsync(string senderId, string receiverId, CancellationToken cancellationToken = default);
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
            chatContent.Messages = await GetMessagesAsync(chatId, senderId, cancellationToken);
        }


        return chatContent;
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
                                        FullName = u.FullName,
                                        ImageProfileUrl = u.ImageProfile != null ? $"{ImageProfileSettings.StoredPath}/{u.ImageProfile}" : null,
                                    })
                                    .FirstAsync(cancellationToken);

        _logger.LogInformation("User information retrieved successfully for user ID: {UserId} ", userId);

        return user;
    }
}





