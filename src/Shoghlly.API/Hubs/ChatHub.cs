using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Shoghlly.API.Hubs;


[Authorize]
public class ChatHub : Hub;
