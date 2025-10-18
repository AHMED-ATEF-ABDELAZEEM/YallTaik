using YallaTalk.Enums;

namespace YallaTalk.Models
{
    public class Message
    {
        public int Id { get; set; }
        public string ChatId { get; set; } = string.Empty;

        public string SenderId { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;

        public DateOnly DateSent { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);
        public TimeOnly TimeSent { get; set; } = TimeOnly.FromDateTime(DateTime.UtcNow);

        public MessageDeliveryStatus DeliveryStatus { get; set; } = MessageDeliveryStatus.Sent;

        public Chat? Chat { get; set; }
        public ApplicationUser? Sender { get; set; }
    }

}
