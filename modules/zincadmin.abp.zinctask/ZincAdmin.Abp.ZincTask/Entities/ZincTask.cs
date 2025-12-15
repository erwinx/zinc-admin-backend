using System;
using System.Diagnostics.CodeAnalysis;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace ZincAdmin.Abp.ZincTask;

public class ZincTask : AuditedAggregateRoot<Guid>, IMultiTenant
{
    public virtual Guid? TenantId { get; protected set; }

    [NotNull]
    public virtual string Title { get; protected set; }

    public virtual TaskLabel Label { get; protected set; }

    public virtual TaskStatus Status { get; protected set; }

    public virtual TaskPriority Priority { get; protected set; }

    /* This constructor is for deserialization / ORM purpose */
#pragma warning disable CS8618
    protected ZincTask()
    {
    }
#pragma warning restore CS8618

    public ZincTask(
        Guid id,
        Guid? tenantId,
        [NotNull] string title,
        TaskLabel label,
        TaskStatus status,
        TaskPriority priority) : base(id)
    {
        TenantId = tenantId;
        Title = Check.NotNullOrWhiteSpace(title, nameof(title));
        Label = label;
        Status = status;
        Priority = priority;
    }

    public void SetTitle([NotNull] string title)
    {
        Title = Check.NotNullOrWhiteSpace(title, nameof(title));
    }

    public void SetLabel(TaskLabel label)
    {
        Label = label;
    }

    public void SetStatus(TaskStatus status)
    {
        Status = status;
    }

    public void SetPriority(TaskPriority priority)
    {
        Priority = priority;
    }
}
