using System.Collections.Generic;
using Riok.Mapperly.Abstractions;
using Volo.Abp.ObjectMapping;
using ZincAdmin.Abp.Chat.Entities;
using ZincAdmin.Abp.Chat.Dtos;

namespace ZincAdmin.Abp.Chat;

[Mapper]
public partial class ChatMappers : 
    IObjectMapper<Message, MessageDto>,
    IObjectMapper<List<Message>, List<MessageDto>>,
    IObjectMapper<ChatUser, ChatUserDto>,
    IObjectMapper<List<ChatUser>, List<ChatUserDto>>
{
    [MapperIgnoreTarget(nameof(MessageDto.SenderName))]
    [MapperIgnoreTarget(nameof(MessageDto.SenderAvatar))]
    [MapperIgnoreSource(nameof(Message.ExtraProperties))]
    [MapperIgnoreSource(nameof(Message.ConcurrencyStamp))]
    public partial MessageDto Map(Message source);

    public partial List<MessageDto> Map(List<Message> source);

    [MapperIgnoreTarget(nameof(MessageDto.SenderName))]
    [MapperIgnoreTarget(nameof(MessageDto.SenderAvatar))]
    [MapperIgnoreSource(nameof(Message.ExtraProperties))]
    [MapperIgnoreSource(nameof(Message.ConcurrencyStamp))]
    private partial void MapTo(Message source, MessageDto destination);

    public MessageDto Map(Message source, MessageDto destination)
    {
        MapTo(source, destination);
        return destination;
    }

    public List<MessageDto> Map(List<Message> source, List<MessageDto> destination)
    {
        return Map(source);
    }

    [MapperIgnoreTarget(nameof(ChatUserDto.IsOnline))]
    [MapperIgnoreTarget(nameof(ChatUserDto.LastMessage))]
    [MapperIgnoreTarget(nameof(ChatUserDto.LastMessageDate))]
    [MapperIgnoreSource(nameof(ChatUser.ExtraProperties))]
    [MapperIgnoreSource(nameof(ChatUser.ConcurrencyStamp))]
    public partial ChatUserDto Map(ChatUser source);

    public partial List<ChatUserDto> Map(List<ChatUser> source);

    [MapperIgnoreTarget(nameof(ChatUserDto.IsOnline))]
    [MapperIgnoreTarget(nameof(ChatUserDto.LastMessage))]
    [MapperIgnoreTarget(nameof(ChatUserDto.LastMessageDate))]
    [MapperIgnoreSource(nameof(ChatUser.ExtraProperties))]
    [MapperIgnoreSource(nameof(ChatUser.ConcurrencyStamp))]
    private partial void MapTo(ChatUser source, ChatUserDto destination);

    public ChatUserDto Map(ChatUser source, ChatUserDto destination)
    {
        MapTo(source, destination);
        return destination;
    }

    public List<ChatUserDto> Map(List<ChatUser> source, List<ChatUserDto> destination)
    {
        return Map(source);
    }
}