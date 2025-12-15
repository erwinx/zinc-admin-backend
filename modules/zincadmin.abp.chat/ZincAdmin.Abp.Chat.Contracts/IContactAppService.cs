using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using ZincAdmin.Abp.Chat.Dtos;

namespace ZincAdmin.Abp.Chat;

public interface IContactAppService : IApplicationService
{
    Task<PagedResultDto<ChatUserDto>> GetListAsync(GetContactsInput input);
}
