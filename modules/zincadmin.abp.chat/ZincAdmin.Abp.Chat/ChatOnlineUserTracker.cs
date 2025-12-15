using System;
using System.Collections.Concurrent;
using Volo.Abp.DependencyInjection;

namespace ZincAdmin.Abp.Chat;

public class ChatOnlineUserTracker : IChatOnlineUserTracker, ISingletonDependency
{
    private readonly ConcurrentDictionary<Guid, int> _onlineUsers = new();

    public void UserConnected(Guid userId)
    {
        _onlineUsers.AddOrUpdate(userId, 1, (key, count) => count + 1);
    }

    public void UserDisconnected(Guid userId)
    {
        _onlineUsers.AddOrUpdate(userId, 0, (key, count) =>
        {
            if (count <= 1) return 0;
            return count - 1;
        });
        
        // Optional: Clean up users with 0 connections to save memory
        if (_onlineUsers.TryGetValue(userId, out var count) && count <= 0)
        {
            _onlineUsers.TryRemove(userId, out _);
        }
    }

    public bool IsOnline(Guid userId)
    {
        return _onlineUsers.TryGetValue(userId, out var count) && count > 0;
    }
}
