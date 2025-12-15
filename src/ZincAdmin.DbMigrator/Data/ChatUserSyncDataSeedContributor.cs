using System;
using System.Threading.Tasks;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Identity;
using Volo.Abp.Uow;
using ZincAdmin.Abp.Chat.Entities;

namespace ZincAdmin.DbMigrator.Data;

public class ChatUserSyncDataSeedContributor : IDataSeedContributor, ITransientDependency
{
    private readonly IIdentityUserRepository _identityUserRepository;
    private readonly IRepository<ChatUser, Guid> _chatUserRepository;

    public ChatUserSyncDataSeedContributor(
        IIdentityUserRepository identityUserRepository,
        IRepository<ChatUser, Guid> chatUserRepository)
    {
        _identityUserRepository = identityUserRepository;
        _chatUserRepository = chatUserRepository;
    }

    [UnitOfWork]
    public async Task SeedAsync(DataSeedContext context)
    {
        var users = await _identityUserRepository.GetListAsync();
        
        foreach (var user in users)
        {
            var chatUser = await _chatUserRepository.FindAsync(user.Id);
            if (chatUser == null)
            {
                chatUser = new ChatUser(
                    user.Id,
                    user.UserName,
                    user.Name,
                    user.Surname,
                    user.Email
                );
                
                await _chatUserRepository.InsertAsync(chatUser);
            }
        }
    }
}
