using System;

namespace ZincAdmin.Abp.Chat;

public interface IChatOnlineUserTracker
{
    void UserConnected(Guid userId);
    void UserDisconnected(Guid userId);
    bool IsOnline(Guid userId);
}
