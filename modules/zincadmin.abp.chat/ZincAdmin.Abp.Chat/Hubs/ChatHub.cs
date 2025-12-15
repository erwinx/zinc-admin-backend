using Microsoft.AspNetCore.Authorization;
using System;
using System.Threading.Tasks;
using Volo.Abp.AspNetCore.SignalR;

namespace ZincAdmin.Abp.Chat.Hubs;

[HubRoute("/signalr-hubs/chat")]
[Authorize]
public class ChatHub : AbpHub
{
    private readonly IChatOnlineUserTracker _onlineUserTracker;

    public ChatHub(IChatOnlineUserTracker onlineUserTracker)
    {
        _onlineUserTracker = onlineUserTracker;
    }

    public override async Task OnConnectedAsync()
    {
        if (CurrentUser.Id.HasValue)
        {
            _onlineUserTracker.UserConnected(CurrentUser.Id.Value);
        }
        
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        if (CurrentUser.Id.HasValue)
        {
            _onlineUserTracker.UserDisconnected(CurrentUser.Id.Value);
        }

        await base.OnDisconnectedAsync(exception);
    }
}
