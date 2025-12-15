using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Security.Claims;
using Xunit;
using ZincAdmin.Abp.Chat.Entities;

namespace ZincAdmin.Abp.Chat.Tests.ApplicationServices;

public class ContactAppService_Tests : ChatIntegrationTestBase
{
    private readonly IContactAppService _contactAppService;
    private readonly IRepository<ChatUser, Guid> _chatUserRepository;
    private readonly IChatOnlineUserTracker _onlineUserTracker;
    private readonly ICurrentPrincipalAccessor _currentPrincipalAccessor;

    public ContactAppService_Tests()
    {
        _contactAppService = GetRequiredService<IContactAppService>();
        _chatUserRepository = GetRequiredService<IRepository<ChatUser, Guid>>();
        _onlineUserTracker = GetRequiredService<IChatOnlineUserTracker>();
        _currentPrincipalAccessor = GetRequiredService<ICurrentPrincipalAccessor>();
    }

    [Fact]
    public async Task GetListAsync_Should_Return_Users_With_Online_Status()
    {
        var user1Id = Guid.NewGuid();
        var user2Id = Guid.NewGuid();

        // Seed users
        await _chatUserRepository.InsertAsync(new ChatUser(user1Id, "user1", "User 1"));
        await _chatUserRepository.InsertAsync(new ChatUser(user2Id, "user2", "User 2"));

        // Set User1 online
        _onlineUserTracker.UserConnected(user1Id);

        // Get list
        // We need to be authorized to call GetListAsync
        using (_currentPrincipalAccessor.Change(new System.Security.Claims.ClaimsPrincipal(new System.Security.Claims.ClaimsIdentity(new[] { new System.Security.Claims.Claim(Volo.Abp.Security.Claims.AbpClaimTypes.UserId, Guid.NewGuid().ToString()) }))))
        {
            var result = await _contactAppService.GetListAsync(new ZincAdmin.Abp.Chat.Dtos.GetContactsInput());

            result.TotalCount.ShouldBeGreaterThanOrEqualTo(2);
            
            var user1Dto = result.Items.FirstOrDefault(u => u.Id == user1Id);
            user1Dto.ShouldNotBeNull();
            user1Dto.IsOnline.ShouldBeTrue();

            var user2Dto = result.Items.FirstOrDefault(u => u.Id == user2Id);
            user2Dto.ShouldNotBeNull();
            user2Dto.IsOnline.ShouldBeFalse();
        }
    }
}
