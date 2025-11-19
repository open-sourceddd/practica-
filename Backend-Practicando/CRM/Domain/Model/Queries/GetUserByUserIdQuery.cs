namespace Backend_Practicando.CRM.Domain.Model.Queries;

/// <summary>
/// Query for retrieving a user by their Guid identifier.
/// </summary>
/// <param name="UserId">The user's Guid identifier.</param>
/// <remarks>
/// Author: [Your Name]
/// </remarks>
public record GetUserByUserIdQuery(Guid UserId);


