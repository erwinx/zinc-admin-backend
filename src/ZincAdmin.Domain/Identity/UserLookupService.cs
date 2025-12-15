using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Identity;
using Volo.Abp.Users;

namespace ZincAdmin.Identity;

public class UserLookupService : IUserLookupService<IUser>, ITransientDependency
{
    private readonly IdentityUserManager _userManager;
    private readonly IIdentityUserRepository _identityUserRepository;

    public UserLookupService(
        IdentityUserManager userManager,
        IIdentityUserRepository identityUserRepository)
    {
        _userManager = userManager;
        _identityUserRepository = identityUserRepository;
    }

    public async Task<IUser?> FindByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _userManager.FindByIdAsync(id.ToString());
    }

    public async Task<IUser?> FindByUserNameAsync(string userName, CancellationToken cancellationToken = default)
    {
        return await _userManager.FindByNameAsync(userName);
    }

    public async Task<List<IUserData>> SearchAsync(string? sorting = null, string? filter = null, int maxResultCount = int.MaxValue, int skipCount = 0, CancellationToken cancellationToken = default)
    {
        var users = await _identityUserRepository.GetListAsync(sorting, maxResultCount, skipCount, filter, cancellationToken: cancellationToken);
        return users.Cast<IUserData>().ToList();
    }

    public async Task<long> GetCountAsync(string? filter = null, CancellationToken cancellationToken = default)
    {
        return await _identityUserRepository.GetCountAsync(filter, cancellationToken: cancellationToken);
    }
}
