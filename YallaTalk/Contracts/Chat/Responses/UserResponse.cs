using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using YallaTalk.Enums;

namespace YallaTalk.Contracts.Chat.Responses
{
    public class ChatListUserResponse
    {
        public string Id { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string? ImageProfileUrl { get; set; }
        public string LastMessage { get; set; } = string.Empty;
        public int UnreadCount { get; set; }
    }

    public class UserResponse
    {
        public string Id { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string? ImageProfileUrl { get; set; }
    }

    public class MessageResponse
    {
        public int Id { get; set; }
        public string SenderId { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public TimeOnly TimeSent { get; set; }
        public bool IsMine { get; set; }
        public MessageDeliveryStatus Status { get; set; }
    }

    public class ChatContentResponse
    {
        public UserResponse? Receiver { get; set; }
        public IEnumerable<MessageResponse>? Messages { get; set; } = [];
    }
}