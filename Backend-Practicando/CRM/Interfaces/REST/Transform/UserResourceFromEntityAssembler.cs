using Backend_Practicando.CRM.Domain.Model.Aggregates;
using Backend_Practicando.CRM.Interfaces.REST.Resources;

namespace Backend_Practicando.CRM.Interfaces.REST.Transform;

/// <summary>
/// Assembler for transforming User entity to UserResource.
/// </summary>
/// <remarks>
/// Author: [Your Name]
/// </remarks>
public static class UserResourceFromEntityAssembler
{
    /// <summary>
    /// Transforms a User entity to a UserResource.
    /// </summary>
    /// <param name="entity">The entity to transform.</param>
    /// <returns>The resource created from the entity.</returns>
    public static UserResource ToResourceFromEntity(User entity)
    {
        return new UserResource(
            entity.UserId,
            entity.FirstName,
            entity.LastName,
            entity.Status,
            entity.SubscriptionChannelType,
            entity.JoinedAt,
            entity.SubscriptionApprovedAt,
            entity.CancellationReportedAt);
    }
}


