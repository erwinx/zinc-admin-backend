using ZincAdmin.Abp.Chat.Tests;
using Microsoft.AspNetCore.Builder;
using Volo.Abp.AspNetCore.TestBase;

var builder = WebApplication.CreateBuilder();
builder.Environment.ContentRootPath = GetWebProjectContentRootPathHelper.Get("ZincAdmin.Abp.Chat.csproj"); 
await builder.RunAbpModuleAsync<ChatTestsModule>(applicationName: "ZincAdmin.Abp.Chat");

public partial class TestProgram
{
}
