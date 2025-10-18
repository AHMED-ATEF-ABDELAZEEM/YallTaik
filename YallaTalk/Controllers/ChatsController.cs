using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace YallaTalk.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ChatsController : ControllerBase
    {
        private readonly IChatService _chatService;

        public ChatsController(IChatService chatService)
        {
            _chatService = chatService;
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