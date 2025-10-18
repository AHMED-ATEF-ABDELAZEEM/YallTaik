using YallaTalk.CustomResult;

namespace YallaTalk.CustomErrors
{
    public static class ChatError
    {
        public static Error InvalidReceiver => new Error("Chat.InvalidReceiver", "The specified receiver does not exist.");
    }
}
