using Backend_Practicando.CRM.Domain.Model.ValueObjects;

namespace Backend_Practicando.CRM.Interfaces.REST.Resources;

/// <summary>
/// Resource representing a user in API responses.
/// </summary>
/// <param name="UserId">The unique identifier (Guid) of the user.</param>
/// <param name="FirstName">The first name of the user.</param>
/// <param name="LastName">The last name of the user.</param>
/// <param name="Status">The status of the user.</param>
/// <param name="SubscriptionChannelType">The subscription channel type.</param>
/// <param name="JoinedAt">The date when the user joined.</param>
/// <param name="SubscriptionApprovedAt">The date when the subscription was approved.</param>
/// <param name="CancellationReportedAt">The date when cancellation was reported.</param>
/// <remarks>
/// Author: [Your Name]
/// </remarks>
public record UserResource(
    Guid UserId,
    string FirstName,
    string LastName,
    EUserStatus Status,
    SubscriptionChannelType? SubscriptionChannelType,
    DateTime? JoinedAt,
    DateTime? SubscriptionApprovedAt,
    DateTime? CancellationReportedAt);


