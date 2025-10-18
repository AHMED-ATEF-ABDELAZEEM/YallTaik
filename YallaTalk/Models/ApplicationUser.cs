using Microsoft.AspNetCore.Identity;

namespace YallaTalk.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;

        public string? ImageProfile { get; set; } = string.Empty;

        public string FullName => $"{FirstName} {LastName}";

        public List<RefreshToken> RefreshTokens { get; set; } = [];
        public ICollection<ChatMember> ChatMembers { get; set; } = [];
    }
}
