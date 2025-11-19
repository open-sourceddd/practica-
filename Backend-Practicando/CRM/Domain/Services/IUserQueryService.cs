using Backend_Practicando.CRM.Domain.Model.Aggregates;
using Backend_Practicando.CRM.Domain.Model.Queries;

namespace Backend_Practicando.CRM.Domain.Services;

/// <summary>
/// Service interface for handling user query operations.
/// </summary>
/// <remarks>
/// Author: [Your Name]
/// </remarks>
public interface IUserQueryService
{
    /// <summary>
    /// Handles the query to get a user by their unique identifier.
    /// </summary>
    /// <param name="query">The get user by ID query.</param>
    /// <returns>The user if found, otherwise null.</returns>
    Task<User?> Handle(GetUserByIdQuery query);
    
    /// <summary>
    /// Handles the query to get a user by their Guid identifier.
    /// </summary>
    /// <param name="query">The get user by Guid query.</param>
    /// <returns>The user if found, otherwise null.</returns>
    Task<User?> Handle(GetUserByUserIdQuery query);
}


