using Backend_Practicando.CRM.Domain.Model.Aggregates;
using Backend_Practicando.CRM.Domain.Model.Commands;

namespace Backend_Practicando.CRM.Domain.Services;


public interface IUserCommandService
{
  
    Task<User?> Handle(CreateUserCommand command);
}


