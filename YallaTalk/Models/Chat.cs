using System.ComponentModel.DataAnnotations.Schema;
using YallaTalk.Enums;

namespace YallaTalk.Models
{
    public class Chat
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public ChatType Type { get; set; } = ChatType.Private;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? LastMessageSentAt { get; set; }

        [ForeignKey(nameof(LastMessage))]
        public int? LastMessageId { get; set; }

         public Message? LastMessage { get; set; }
        public ICollection<ChatMember> ChatMembers { get; set; } = [];
        public ICollection<Message> Messages { get; set; } = [];
    }

}
