using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Mapperly;
using Volo.Abp.Modularity;
using Volo.Abp.Application;
using Volo.Abp.EntityFrameworkCore;
using ZincAdmin.Abp.ZincTask.Data;
using ZincAdmin.Abp.ZincTask.Data.Repositories;
using Volo.Abp.AspNetCore.Mvc;

namespace ZincAdmin.Abp.ZincTask;

[DependsOn(
    typeof(ZincTaskContractsModule),
    typeof(AbpDddApplicationModule),
    typeof(AbpMapperlyModule),
    typeof(AbpAspNetCoreMvcModule),
    typeof(AbpEntityFrameworkCoreModule)
)]
public class ZincTaskModule : AbpModule
{
    public override void PreConfigureServices(ServiceConfigurationContext context)
    {
        PreConfigure<IMvcBuilder>(mvcBuilder =>
        {
            mvcBuilder.AddApplicationPartIfNotExists(typeof(ZincTaskModule).Assembly);
        });
    }
    
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddMapperlyObjectMapper<ZincTaskModule>();
        
        context.Services.AddAbpDbContext<ZincTaskDbContext>(options =>
        {
            options.AddDefaultRepositories<IZincTaskDbContext>(includeAllEntities: true);
            
            options.AddRepository<ZincTask, EfCoreZincTaskRepository>();
        });

        Configure<AbpAspNetCoreMvcOptions>(options =>
        {
            options.ConventionalControllers.Create(typeof(ZincTaskModule).Assembly, opts =>
            {
                opts.RootPath = ZincTaskRemoteServiceConsts.ModuleName;
                opts.RemoteServiceName = ZincTaskRemoteServiceConsts.RemoteServiceName;

                opts.ControllerModelConfigurer = (controllerModel) =>
                {
                    if (controllerModel.ControllerType.AsType() == typeof(ZincTaskAppService))
                    {
                        controllerModel.ControllerName = "Tasks";
                    }
                };
            });
        });
    }
}

