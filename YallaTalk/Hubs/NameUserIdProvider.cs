using System.Security.Claims;
using Microsoft.AspNetCore.SignalR;

namespace YallaTalk.Hubs
{
    public class NameUserIdProvider : IUserIdProvider
    {
        public virtual string? GetUserId(HubConnectionContext connection)
        {
            // Extract UserId from JWT token's NameIdentifier claim
            return connection.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        }
    }
}
