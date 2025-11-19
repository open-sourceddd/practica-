using Backend_Practicando.CRM.Domain.Model.Commands;
using Backend_Practicando.CRM.Interfaces.REST.Resources;

namespace Backend_Practicando.CRM.Interfaces.REST.Transform;

/// <summary>
/// Assembler for transforming CreateUserResource to CreateUserCommand.
/// </summary>
/// <remarks>
/// Author: [Your Name]
/// </remarks>
public static class CreateUserCommandFromResourceAssembler
{
    /// <summary>
    /// Transforms a CreateUserResource to a CreateUserCommand.
    /// </summary>
    /// <param name="resource">The resource to transform.</param>
    /// <returns>The command created from the resource.</returns>
    public static CreateUserCommand ToCommandFromResource(CreateUserResource resource)
    {
        return new CreateUserCommand(
            resource.FirstName,
            resource.LastName,
            resource.Status,
            resource.SubscriptionChannelType,
            resource.JoinedAt,
            resource.SubscriptionApprovedAt,
            resource.CancellationReportedAt);
    }
}


