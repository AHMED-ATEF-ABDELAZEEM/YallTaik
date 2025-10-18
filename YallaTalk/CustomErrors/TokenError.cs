using YallaTalk.CustomResult;

namespace YallaTalk.CustomErrors
{
    public class TokenError
    {
        public static Error InvalidToken => new Error("Token.Invalid", "Invalid Token or Expired");
    }
}
