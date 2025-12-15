using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using Volo.Abp;
using Volo.Abp.Security.Claims;
using Volo.Abp.Users;
using Xunit;
using ZincAdmin.Abp.Chat.Dtos;

namespace ZincAdmin.Abp.Chat.Tests.ApplicationServices;

public class MessageAppService_Tests : ChatIntegrationTestBase
{
    private readonly IMessageAppService _messageAppService;
    private readonly ICurrentPrincipalAccessor _currentPrincipalAccessor;
    private readonly IUserLookupService<IUser> _userLookupService;

    public MessageAppService_Tests()
    {
        _messageAppService = GetRequiredService<IMessageAppService>();
        _currentPrincipalAccessor = GetRequiredService<ICurrentPrincipalAccessor>();
        _userLookupService = GetRequiredService<IUserLookupService<IUser>>();
    }

    private IDisposable SetUser(Guid userId, string userName = "admin")
    {
        var claims = new List<Claim>
        {
            new Claim(AbpClaimTypes.UserId, userId.ToString()),
            new Claim(AbpClaimTypes.UserName, userName)
        };
        var identity = new ClaimsIdentity(claims, "Test");
        var principal = new ClaimsPrincipal(identity);

        return _currentPrincipalAccessor.Change(principal);
    }

    [Fact]
    public async Task SendMessageAsync_Should_Send_Message()
    {
        var senderId = Guid.NewGuid();
        var receiverId = Guid.NewGuid();
        var content = "Hello World";

        using (SetUser(senderId))
        {
            var result = await _messageAppService.SendMessageAsync(new SendMessageInput
            {
                ReceiverId = receiverId,
                Content = content
            });

            result.ShouldNotBeNull();
            result.SenderId.ShouldBe(senderId);
            result.ReceiverId.ShouldBe(receiverId);
            result.Content.ShouldBe(content);
            result.SenderName.ShouldBe("User " + senderId); // From TestUserLookupService
        }
    }

    [Fact]
    public async Task GetMessagesAsync_Should_Return_Messages()
    {
        var user1Id = Guid.NewGuid();
        var user2Id = Guid.NewGuid();

        // User1 sends message to User2
        using (SetUser(user1Id))
        {
            await _messageAppService.SendMessageAsync(new SendMessageInput
            {
                ReceiverId = user2Id,
                Content = "Message 1"
            });
        }

        // User2 sends message to User1
        using (SetUser(user2Id))
        {
            await _messageAppService.SendMessageAsync(new SendMessageInput
            {
                ReceiverId = user1Id,
                Content = "Message 2"
            });
        }

        // User1 gets messages with User2
        using (SetUser(user1Id))
        {
            var result = await _messageAppService.GetMessagesAsync(new GetMessagesInput
            {
                TargetUserId = user2Id
            });

            result.TotalCount.ShouldBe(2);
            result.Items.Count.ShouldBe(2);
            result.Items[0].Content.ShouldBe("Message 2"); // Latest first
            result.Items[1].Content.ShouldBe("Message 1");
        }
    }
}
