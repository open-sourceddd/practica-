using Backend_Practicando.Shared.Domain.Repositories;
using Backend_Practicando.Shared.Infrastructure.Persistence.EFC.Configuration;

namespace Backend_Practicando.Shared.Infrastructure.Persistence.EFC.Repositories;

public class UnitOfWork(AppDbContext context) : IUnitOfWork
{
    public async Task CompleteAsync()
    {
        await context.SaveChangesAsync();
    }
}


