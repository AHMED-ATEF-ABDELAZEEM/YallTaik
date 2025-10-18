using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace YallaTalk.Contracts.Message.Requests
{
public class SendMessageRequest
{
    public string ReceiverId { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
}
}