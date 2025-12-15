using System;
using System.ComponentModel.DataAnnotations;

namespace ZincAdmin.Abp.Chat.Dtos;

public class SendMessageInput
{
    public Guid ReceiverId { get; set; }
    
    [Required]
    public string Content { get; set; } = string.Empty;
}
