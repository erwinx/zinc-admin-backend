using System;
using Volo.Abp.Auditing;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace ZincAdmin.Abp.ZincTask;

public class ZincTaskFavorite : Entity, IMultiTenant, IHasCreationTime
{
    public virtual Guid? TenantId { get; protected set; }
    
    public virtual Guid UserId { get; protected set; }
    
    public virtual Guid TaskId { get; protected set; }
    
    public virtual DateTime CreationTime { get; set; }

    protected ZincTaskFavorite()
    {
    }

    public ZincTaskFavorite(Guid userId, Guid taskId, Guid? tenantId)
    {
        UserId = userId;
        TaskId = taskId;
        TenantId = tenantId;
        CreationTime = DateTime.Now;
    }

    public override object[] GetKeys()
    {
        return new object[] { UserId, TaskId };
    }
}
