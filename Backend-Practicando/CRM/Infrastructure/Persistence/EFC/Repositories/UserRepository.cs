using Backend_Practicando.CRM.Domain.Model.Aggregates;
using Backend_Practicando.CRM.Domain.Repositories;
using Backend_Practicando.Shared.Infrastructure.Persistence.EFC.Configuration;
using Backend_Practicando.Shared.Infrastructure.Persistence.EFC.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Backend_Practicando.CRM.Infrastructure.Persistence.EFC.Repositories;


public class UserRepository(AppDbContext context) : BaseRepository<User>(context), IUserRepository
{
 
    public async Task<User?> FindByUserIdAsync(Guid userId)
    {
        return await Context.Set<User>()
            .FirstOrDefaultAsync(u => u.UserId == userId);
    }

 
    public async Task<User?> FindByFirstNameAndLastNameAsync(string firstName, string lastName)
    {
        return await Context.Set<User>()
            .FirstOrDefaultAsync(u => u.FirstName == firstName && u.LastName == lastName);
    }
}


