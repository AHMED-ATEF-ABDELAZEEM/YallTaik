using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace YallaTalk.Hubs
{
    [Authorize]
    public class ChatHub : Hub
    {
        private readonly ILogger<ChatHub> _logger;

        public ChatHub(ILogger<ChatHub> logger)
        {
            _logger = logger;
        }

        public override async Task OnConnectedAsync()
        {
            var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            
            if (userId != null)
            {
                _logger.LogInformation("User {UserId} connected with connection ID: {ConnectionId}", userId, Context.ConnectionId);
            }
            else
            {
                _logger.LogWarning("User connected without valid user ID. Connection ID: {ConnectionId}", Context.ConnectionId);
            }

            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            
            if (userId != null)
            {
                _logger.LogInformation("User {UserId} disconnected. Connection ID: {ConnectionId}", userId, Context.ConnectionId);
            }
            else
            {
                _logger.LogWarning("User disconnected without valid user ID. Connection ID: {ConnectionId}", Context.ConnectionId);
            }

            if (exception != null)
            {
                _logger.LogError(exception, "User {UserId} disconnected with error", userId);
            }

            await base.OnDisconnectedAsync(exception);
        }
    }
}
