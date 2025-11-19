using Backend_Practicando.CRM.Domain.Model.ValueObjects;

namespace Backend_Practicando.CRM.Interfaces.REST.Resources;

/// <summary>
/// Resource for creating a new user.
/// </summary>
/// <param name="FirstName">The first name of the user (required, 4-40 characters).</param>
/// <param name="LastName">The last name of the user (required, 4-40 characters).</param>
/// <param name="Status">The status of the user (optional, defaults to Active).</param>
/// <param name="SubscriptionChannelType">The subscription channel type (optional).</param>
/// <param name="JoinedAt">The date when the user joined (optional).</param>
/// <param name="SubscriptionApprovedAt">The date when the subscription was approved (optional).</param>
/// <param name="CancellationReportedAt">The date when cancellation was reported (optional).</param>
/// <remarks>
/// Author: [Your Name]
/// </remarks>
public record CreateUserResource(
    string FirstName,
    string LastName,
    EUserStatus? Status,
    SubscriptionChannelType? SubscriptionChannelType,
    DateTime? JoinedAt,
    DateTime? SubscriptionApprovedAt,
    DateTime? CancellationReportedAt);


