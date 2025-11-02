using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace YallaTalk.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize]
    public class ChatsController : ControllerBase
    {
        private readonly IChatService _chatService;

        public ChatsController(IChatService chatService)
        {
            _chatService = chatService;
        }

        [HttpGet("users")]
        public async Task<IActionResult> GetUserChats([FromQuery] string? LastChatId, [FromQuery] int pageSize, CancellationToken cancellationToken)
        {
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value!;
            var chats = await _chatService.GetUserChatsAsync(currentUserId, LastChatId, pageSize, cancellationToken);
            return Ok(chats);
        }

        [HttpGet("users/discover")]
        public async Task<IActionResult> DiscoverNewUsers(CancellationToken cancellationToken)
        {
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value!;
            var users = await _chatService.DiscoverNewUsersAsync(currentUserId, cancellationToken);
            return Ok(users);
        }

        [HttpGet("{receiverId}")]
        public async Task<IActionResult> GetChatContent(string receiverId, CancellationToken cancellationToken = default)
        {
            var senderId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var chatContent = await _chatService.GetChatContentAsync(senderId, receiverId, cancellationToken);
            return Ok(chatContent);
        }
    }
}