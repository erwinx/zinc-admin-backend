using System;
using Volo.Abp.Domain.Repositories;

namespace ZincAdmin.Abp.ZincTask;

public interface IZincTaskRepository : IRepository<ZincTask, Guid>
{
}

