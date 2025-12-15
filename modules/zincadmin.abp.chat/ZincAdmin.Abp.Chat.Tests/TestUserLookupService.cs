#nullable enable
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Users;

namespace ZincAdmin.Abp.Chat.Tests;

public class TestUserLookupService : IUserLookupService<IUser>, ITransientDependency
{
    public Task<IUser?> FindByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return Task.FromResult<IUser?>(new User(id, "user_" + id, "User " + id));
    }

    public Task<IUser?> FindByUserNameAsync(string userName, CancellationToken cancellationToken = default)
    {
        return Task.FromResult<IUser?>(new User(Guid.NewGuid(), userName, userName));
    }

    public Task<long> GetCountAsync(string? filter = null, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(0L);
    }

    public Task<List<IUserData>> SearchAsync(string? sorting = null, string? filter = null, int maxResultCount = 2147483647, int skipCount = 0, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(new List<IUserData>());
    }

    private class User : IUser
    {
        public Guid Id { get; }
        public string UserName { get; }
        public string? Name { get; }
        public string? Surname { get; }
        public string? Email { get; }
        public string? PhoneNumber { get; }
        public bool IsActive { get; }
        public bool EmailConfirmed { get; }
        public bool PhoneNumberConfirmed { get; }
        public Guid? TenantId { get; }
        public ExtraPropertyDictionary ExtraProperties { get; } = new();

        public User(Guid id, string userName, string name)
        {
            Id = id;
            UserName = userName;
            Name = name;
            IsActive = true;
        }

        public object?[] GetKeys()
        {
            return new object[] { Id };
        }
    }
}
