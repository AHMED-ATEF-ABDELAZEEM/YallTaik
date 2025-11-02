namespace YallaTalk.Models
{
    public class ChatMember
    {
        public int Id { get; set; }
        public string ChatId { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public DateTime JoinedAt { get; set; } = DateTime.UtcNow;

        public int? LastReadMessageId { get; set; }
        public Message? LastReadMessage { get; set; }

        public Chat? Chat { get; set; }
        public ApplicationUser? User { get; set; }
    }

}
