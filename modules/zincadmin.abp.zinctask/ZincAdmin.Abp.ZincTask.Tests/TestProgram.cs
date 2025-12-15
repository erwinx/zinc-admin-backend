using ZincAdmin.Abp.ZincTask.Tests;
using Microsoft.AspNetCore.Builder;
using Volo.Abp.AspNetCore.TestBase;

var builder = WebApplication.CreateBuilder();
builder.Environment.ContentRootPath = GetWebProjectContentRootPathHelper.Get("ZincAdmin.Abp.ZincTask.csproj"); 
await builder.RunAbpModuleAsync<ZincTaskTestsModule>(applicationName: "ZincAdmin.Abp.ZincTask");

public partial class TestProgram
{
}

