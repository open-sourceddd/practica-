using Backend_Practicando.CRM.Domain.Model.Aggregates;
using Backend_Practicando.Shared.Domain.Repositories;

namespace Backend_Practicando.CRM.Domain.Repositories;


public interface IUserRepository : IBaseRepository<User>
{
  
    Task<User?> FindByUserIdAsync(Guid userId);
    
    Task<User?> FindByFirstNameAndLastNameAsync(string firstName, string lastName);
}


