using Backend_Practicando.CRM.Domain.Model.Aggregates;
using Backend_Practicando.CRM.Domain.Model.Commands;
using Backend_Practicando.CRM.Domain.Repositories;
using Backend_Practicando.CRM.Domain.Services;
using Backend_Practicando.Shared.Domain.Repositories;

namespace Backend_Practicando.CRM.Application.Internal.CommandServices;


public class UserCommandService(
    IUserRepository userRepository,
    IUnitOfWork unitOfWork) : IUserCommandService
{
    public async Task<User?> Handle(CreateUserCommand command)
    {
        // Check if a user with the same first name and last name already exists
        var existingUser = await userRepository
            .FindByFirstNameAndLastNameAsync(command.FirstName, command.LastName);
        if (existingUser is not null)
            throw new Exception("A user with the same first name and last name already exists.");
        
        var user = new User(command);
        try
        {
            await userRepository.AddAsync(user);
            await unitOfWork.CompleteAsync();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return null;
        }

        return user;
    }
}


