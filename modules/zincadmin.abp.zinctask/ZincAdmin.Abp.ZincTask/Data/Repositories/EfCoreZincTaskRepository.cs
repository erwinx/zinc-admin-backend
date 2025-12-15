using System;
using ZincAdmin.Abp.ZincTask.Data;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace ZincAdmin.Abp.ZincTask.Data.Repositories;

public class EfCoreZincTaskRepository : EfCoreRepository<ZincTaskDbContext, ZincTask, Guid>, IZincTaskRepository
{
    public EfCoreZincTaskRepository(IDbContextProvider<ZincTaskDbContext> dbContextProvider) : base(dbContextProvider)
    {
    }
}

