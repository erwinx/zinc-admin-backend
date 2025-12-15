using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Entities.Events.Distributed;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.EventBus.Distributed;
using Volo.Abp.Uow;
using Volo.Abp.Users;
using ZincAdmin.Abp.Chat.Entities;

namespace ZincAdmin.Abp.Chat;

public class ChatUserEventHandler :
    IDistributedEventHandler<EntityCreatedEto<UserEto>>,
    IDistributedEventHandler<EntityUpdatedEto<UserEto>>,
    IDistributedEventHandler<EntityDeletedEto<UserEto>>,
    ITransientDependency
{
    private readonly IRepository<ChatUser, Guid> _chatUserRepository;
    private readonly ILogger<ChatUserEventHandler> _logger;
    private readonly IUnitOfWorkManager _unitOfWorkManager;

    public ChatUserEventHandler(
        IRepository<ChatUser, Guid> chatUserRepository,
        ILogger<ChatUserEventHandler> logger,
        IUnitOfWorkManager unitOfWorkManager)
    {
        _chatUserRepository = chatUserRepository;
        _logger = logger;
        _unitOfWorkManager = unitOfWorkManager;
    }

    /// <summary>
    /// Handle user creation event
    /// </summary>
    public async Task HandleEventAsync(EntityCreatedEto<UserEto> eventData)
    {
        using var uow = _unitOfWorkManager.Begin(requiresNew: true, isTransactional: true);

        try
        {
            var user = new ChatUser(
                eventData.Entity.Id,
                eventData.Entity.UserName,
                eventData.Entity.UserName,
                eventData.Entity.Surname,
                eventData.Entity.Email
            );

            await _chatUserRepository.InsertAsync(user, autoSave: true);
            await uow.CompleteAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create ChatUser {Id}", eventData.Entity.Id);
            throw;
        }
    }

    /// <summary>
    /// Handle User update event
    /// </summary>
    public async Task HandleEventAsync(EntityUpdatedEto<UserEto> eventData)
    {
        using var uow = _unitOfWorkManager.Begin(requiresNew: true, isTransactional: true);

        try
        {
            var user = await _chatUserRepository.FindAsync(eventData.Entity.Id);

            if (user != null)
            {
                user.UserName = eventData.Entity.UserName;
                user.Name = eventData.Entity.Name;
                user.Surname = eventData.Entity.Surname;
                user.Email = eventData.Entity.Email;

                await _chatUserRepository.UpdateAsync(user, autoSave: true);
                await uow.CompleteAsync();
            }
            else
            {
                _logger.LogWarning("ChatUser {Id} not found for update", eventData.Entity.Id);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update ChatUser {Id}", eventData.Entity.Id);
            throw;
        }
    }

    /// <summary>
    /// Handle user delete event
    /// </summary>
    public async Task HandleEventAsync(EntityDeletedEto<UserEto> eventData)
    {
        using var uow = _unitOfWorkManager.Begin(requiresNew: true, isTransactional: false);

        try
        {
            await _chatUserRepository.DeleteAsync(eventData.Entity.Id);
            await uow.CompleteAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete ChatUser {Id}", eventData.Entity.Id);
            throw;
        }
    }
}