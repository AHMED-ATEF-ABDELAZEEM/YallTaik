# SignalR ChatHub Setup - Complete

## Files Created

### 1. `Hubs/ChatHub.cs`
- Main SignalR hub with `[Authorize]` attribute
- Overrides `OnConnectedAsync` and `OnDisconnectedAsync`
- Logs user connections and disconnections with userId and connectionId
- Handles disconnection errors gracefully

### 2. `Hubs/NameUserIdProvider.cs`
- Custom `IUserIdProvider` implementation
- Extracts userId from JWT token's `NameIdentifier` claim
- Allows SignalR to map userId → connectionId automatically

## Program.cs Changes

### Services Registration (Added)
```csharp
// Add SignalR
builder.Services.AddSignalR();
builder.Services.AddSingleton<IUserIdProvider, NameUserIdProvider>();
```

### CORS Configuration (Updated)
```csharp
options.AddPolicy("AllowAll", policy =>
{
    policy.SetIsOriginAllowed(_ => true)
          .AllowAnyMethod()
          .AllowAnyHeader()
          .AllowCredentials(); // Required for SignalR
});
```
**Note:** Changed from `AllowAnyOrigin()` to `SetIsOriginAllowed(_ => true)` because SignalR with credentials requires this pattern.

### Endpoint Mapping (Added)
```csharp
app.MapHub<ChatHub>("/chatHub");
```

### Using Statements (Added)
```csharp
using Microsoft.AspNetCore.SignalR;
using YallaTalk.Hubs;
```

## How It Works

1. **User Connects:**
   - Frontend connects to `wss://your-domain/chatHub` with JWT token
   - `NameUserIdProvider` extracts userId from token
   - SignalR internally maps: `userId → [connectionId1, connectionId2, ...]`
   - `OnConnectedAsync` logs the connection

2. **Multiple Connections:**
   - Same user can connect from web + mobile
   - All connections are tracked under same userId
   - When you send to `Clients.User(userId)`, message goes to ALL connections

3. **User Disconnects:**
   - SignalR removes connectionId from internal mapping
   - `OnDisconnectedAsync` logs the disconnection

## Next Steps

To send messages to users, add hub methods like:

```csharp
public async Task SendMessage(string receiverId, string message)
{
    var senderId = Context.UserIdentifier; // userId from token
    
    // Send to receiver's all connections
    await Clients.User(receiverId).SendAsync("ReceiveMessage", new 
    {
        SenderId = senderId,
        Message = message,
        Timestamp = DateTime.UtcNow
    });
}
```

## Frontend Connection (JavaScript Example)

```javascript
const connection = new signalR.HubConnectionBuilder()
    .withUrl("http://localhost:5000/chatHub", {
        accessTokenFactory: () => localStorage.getItem('accessToken')
    })
    .withAutomaticReconnect()
    .build();

// Start connection
await connection.start();
console.log("Connected to ChatHub");

// Listen for messages
connection.on("ReceiveMessage", (data) => {
    console.log(`Message from ${data.senderId}: ${data.message}`);
});
```

## Testing

1. Run the application: `dotnet run`
2. SignalR hub will be available at: `http://localhost:5000/chatHub`
3. Use browser DevTools → Network → WS tab to see WebSocket connection
4. Check logs for connection/disconnection messages

