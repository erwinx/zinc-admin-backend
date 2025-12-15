using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Mapperly;
using Volo.Abp.Modularity;
using Volo.Abp.Application;
using Volo.Abp.EntityFrameworkCore;
using ZincAdmin.Abp.Chat.Data;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.Users;
using Volo.Abp.AspNetCore.SignalR;
using Volo.Abp.ObjectMapping;
using ZincAdmin.Abp.Chat.Entities;
using ZincAdmin.Abp.Chat.Dtos;
using System.Collections.Generic;

namespace ZincAdmin.Abp.Chat;

[DependsOn(
    typeof(ChatContractsModule),
    typeof(AbpDddApplicationModule),
    typeof(AbpMapperlyModule),
    typeof(AbpAspNetCoreMvcModule),
    typeof(AbpEntityFrameworkCoreModule),
    typeof(AbpUsersDomainModule),
    typeof(AbpAspNetCoreSignalRModule)
)]
public class ChatModule : AbpModule
{
    public override void PreConfigureServices(ServiceConfigurationContext context)
    {
        PreConfigure<IMvcBuilder>(mvcBuilder =>
        {
            mvcBuilder.AddApplicationPartIfNotExists(typeof(ChatModule).Assembly);
        });
    }
    
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        Configure<AbpAspNetCoreMvcOptions>(options =>
        {
            options.ConventionalControllers.Create(typeof(ChatModule).Assembly);
        });

        context.Services.AddMapperlyObjectMapper<ChatModule>();
        
        context.Services.AddAbpDbContext<ChatDbContext>(options =>
        {
            options.AddDefaultRepositories<IChatDbContext>(includeAllEntities: true);
            
            /* Add custom repositories here. Example:
             * options.AddRepository<Question, EfCoreQuestionRepository>();
             */
        });

        context.Services.AddTransient<IMessageAppService, MessageAppService>();
        context.Services.AddTransient<IContactAppService, ContactAppService>();
        
        context.Services.AddTransient<ChatMappers>();
        context.Services.AddTransient<IObjectMapper<Message, MessageDto>, ChatMappers>();
        context.Services.AddTransient<IObjectMapper<List<Message>, List<MessageDto>>, ChatMappers>();
        context.Services.AddTransient<IObjectMapper<ChatUser, ChatUserDto>, ChatMappers>();
        context.Services.AddTransient<IObjectMapper<List<ChatUser>, List<ChatUserDto>>, ChatMappers>();
    }
}
