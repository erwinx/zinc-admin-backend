using System;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using Volo.Abp.Users;
using Xunit;

namespace ZincAdmin.Abp.Chat.Tests.ApplicationServices;

public class ChatUserEventHandler_Tests : ChatIntegrationTestBase
{
    [Fact]
    public async Task Should_Handle_Concurrent_Update_Events_Without_Tracking_Conflict()
    {
        var handler = GetRequiredService<ChatUserEventHandler>();
        // Using reflection to find UserEto and Event types
        var assemblies = AppDomain.CurrentDomain.GetAssemblies();
        var userEtoType = assemblies.SelectMany(a => a.GetTypes()).FirstOrDefault(t => t.Name == "UserEto");
        userEtoType.ShouldNotBeNull();

        var entityUpdatedEtoTypeDef = assemblies.SelectMany(a => a.GetTypes()).FirstOrDefault(t => t.Name == "EntityUpdatedEto`1");
        entityUpdatedEtoTypeDef.ShouldNotBeNull();
        var entityUpdatedEtoType = entityUpdatedEtoTypeDef.MakeGenericType(userEtoType);

        // build UserEto instance
        var id = Guid.NewGuid();
        var userEto = Activator.CreateInstance(userEtoType);
        var idProp = userEtoType.GetProperty("Id");
        var userNameProp = userEtoType.GetProperty("UserName");
        var nameProp = userEtoType.GetProperty("Name");
        var surnameProp = userEtoType.GetProperty("Surname");
        var emailProp = userEtoType.GetProperty("Email");

        idProp.SetValue(userEto, id);
        userNameProp.SetValue(userEto, "concurrentUser");
        nameProp.SetValue(userEto, "Concurrent");
        surnameProp.SetValue(userEto, "User");
        emailProp.SetValue(userEto, "email1@example.com");

        // construct the EntityUpdatedEto<T> with userEto
        var ctor = entityUpdatedEtoType.GetConstructors().FirstOrDefault(c => c.GetParameters().Length == 1 && c.GetParameters()[0].ParameterType == userEtoType);
        ctor.ShouldNotBeNull();
        var eventData1 = ctor.Invoke(new[] { userEto });

        // create a second event with a different email
        var userEto2 = Activator.CreateInstance(userEtoType);
        idProp.SetValue(userEto2, id);
        userNameProp.SetValue(userEto2, "concurrentUser");
        nameProp.SetValue(userEto2, "Concurrent");
        surnameProp.SetValue(userEto2, "User");
        emailProp.SetValue(userEto2, "email2@example.com");
        var eventData2 = ctor.Invoke(new[] { userEto2 });

        // Invoke handler concurrently
        var method = handler.GetType().GetMethod("HandleEventAsync", new[] { entityUpdatedEtoType });
        method.ShouldNotBeNull();

        var t1 = (Task)method.Invoke(handler, new[] { eventData1 })!;
        var t2 = (Task)method.Invoke(handler, new[] { eventData2 })!;
        await Task.WhenAll(t1, t2);

        // iterate ChatUser repository to assert only one ChatUser exists with the id
        var chatRepo = GetRequiredService<Volo.Abp.Domain.Repositories.IRepository<ZincAdmin.Abp.Chat.Entities.ChatUser, Guid>>();
        var chatUser = await chatRepo.FindAsync(id);
        chatUser.ShouldNotBeNull();
        // email should be one of the updated values (no exception thrown)
        (chatUser.Email == "email1@example.com" || chatUser.Email == "email2@example.com").ShouldBeTrue();
    }
}
