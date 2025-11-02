using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using YallaTalk.Contracts.Chat.Responses;
using YallaTalk.Contracts.Message.Requests;
using YallaTalk.CustomErrors;
using YallaTalk.CustomResult;
using YallaTalk.Hubs;
using YallaTalk.Models;
using YallaTalk.Persistence;

namespace YallaTalk.Services
{
    public interface IMessageService
    {
        Task<Result> SendMessageAsync(string senderId, SendMessageRequest request, CancellationToken cancellationToken = default);
    }

    public class MessageService : IMessageService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<MessageService> _logger;

        private readonly IHubContext<ChatHub> _chatHubContext;

        public MessageService(AppDbContext context, ILogger<MessageService> logger, IHubContext<ChatHub> chatHubContext)
        {
            _context = context;
            _logger = logger;
            _chatHubContext = chatHubContext;
        }

        public async Task<Result> SendMessageAsync(string senderId, SendMessageRequest request, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Start Sending message from user ID: {SenderId} to user ID: {ReceiverId}", senderId, request.ReceiverId);

            var newMessage = new Message
            {
                SenderId = senderId,
                Content = request.Content,
            };

            bool isValidReceiver = await _context.Users.AnyAsync(u => u.Id == request.ReceiverId);
            if (!isValidReceiver)
            {
                _logger.LogWarning("Send message failed: Invalid receiver ID: {ReceiverId}", request.ReceiverId);
                return Result.Failure(ChatError.InvalidReceiver);
            }

            var chat = await _context.Chats
                .Where(c => c.ChatMembers.Any(cm => cm.UserId == senderId)
                    && c.ChatMembers.Any(cm => cm.UserId == request.ReceiverId))
                .FirstOrDefaultAsync();

            if (chat == null)
            {
                await GenerateNewChatAsync(senderId, request.ReceiverId, newMessage);
            }
            else
            {
                await AddMessageToChatAsync(chat, newMessage);
            }

            await NotifyUserAsync(request.ReceiverId, newMessage);

            _logger.LogInformation("Message sent successfully from user ID: {SenderId} to user ID: {ReceiverId}", senderId, request.ReceiverId);
            return Result.Success();
        }

        private async Task GenerateNewChatAsync(string senderId, string receiverId, Message message)
        {
            _logger.LogInformation("Creating new chat between user ID: {SenderId} and user ID: {ReceiverId}", senderId, receiverId);

            var newChat = new Chat
            {
                ChatMembers = new List<ChatMember>
            {
                new ChatMember { UserId = senderId },
                new ChatMember { UserId = receiverId }
            },
                Messages = new List<Message> { message }
            };

            await _context.Chats.AddAsync(newChat);
            await _context.SaveChangesAsync();

            newChat.LastMessageId = message.Id;
            await _context.Chats
                .Where(c => c.Id == newChat.Id)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(c => c.LastMessageId, message.Id)
                    .SetProperty(c => c.LastMessageSentAt, message.SentAt)
                );

            _logger.LogInformation("New chat created successfully between user ID: {SenderId} and user ID: {ReceiverId}", senderId, receiverId);
        }

        private async Task AddMessageToChatAsync(Chat chat, Message message)
        {
            _logger.LogInformation("Adding message to existing chat ID: {ChatId}", chat.Id);

            message.ChatId = chat.Id;
            await _context.Messages.AddAsync(message);
            await _context.SaveChangesAsync();

            chat.LastMessageId = message.Id;
            await _context.Chats
                .Where(c => c.Id == chat.Id)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(c => c.LastMessageId, message.Id)
                    .SetProperty(c => c.LastMessageSentAt, message.SentAt)
                );

             _logger.LogInformation("Message added successfully to chat ID: {ChatId}", chat.Id);
        }


       private async Task NotifyUserAsync(string receiverId, Message message)
        {
            _logger.LogInformation("Notifying user ID: {ReceiverId} about new message ID: {MessageId}", receiverId, message.Id);

            var messageResponse = new MessageResponse
            {
                Id = message.Id,
                SenderId = message.SenderId,
                Content = message.Content,
                SentAt = message.SentAt,
                Status = message.DeliveryStatus,
                IsMine = false
            };

            await _chatHubContext.Clients.User(receiverId).SendAsync("ReceiveNewMessage", messageResponse);

            _logger.LogInformation("User ID: {ReceiverId} notified successfully about new message ID: {MessageId}", receiverId, message.Id);
        }

    }
}