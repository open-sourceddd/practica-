using Backend_Practicando.CRM.Domain.Model.ValueObjects;

namespace Backend_Practicando.CRM.Domain.Model.Commands;


public record CreateUserCommand(
    string FirstName,
    string LastName,
    EUserStatus? Status,
    SubscriptionChannelType? SubscriptionChannelType,
    DateTime? JoinedAt,
    DateTime? SubscriptionApprovedAt,
    DateTime? CancellationReportedAt);


