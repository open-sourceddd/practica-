using Backend_Practicando.CRM.Domain.Model.Aggregates;
using Backend_Practicando.CRM.Domain.Model.Queries;
using Backend_Practicando.CRM.Domain.Repositories;
using Backend_Practicando.CRM.Domain.Services;

namespace Backend_Practicando.CRM.Application.Internal.QueryServices;


public class UserQueryService(
    IUserRepository userRepository)
: IUserQueryService
{

    public async Task<User?> Handle(GetUserByIdQuery query)
    {
        return await userRepository.FindByIdAsync(query.Id);
    }
    
    public async Task<User?> Handle(GetUserByUserIdQuery query)
    {
        return await userRepository.FindByUserIdAsync(query.UserId);
    }
}


