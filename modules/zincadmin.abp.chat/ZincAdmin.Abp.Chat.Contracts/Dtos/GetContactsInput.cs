using Volo.Abp.Application.Dtos;

namespace ZincAdmin.Abp.Chat.Dtos;

public class GetContactsInput : PagedAndSortedResultRequestDto
{
    public string? Filter { get; set; }
}
