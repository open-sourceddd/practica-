using Backend_Practicando.CRM.Domain.Model.Commands;
using Backend_Practicando.CRM.Domain.Model.ValueObjects;

namespace Backend_Practicando.CRM.Domain.Model.Aggregates;

public partial class User
{
    public int Id { get; }
    public Guid UserId { get; private set; }
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public EUserStatus Status { get; private set; }
    public SubscriptionChannelType? SubscriptionChannelType { get; private set; }
    public DateTime? JoinedAt { get; private set; }
    public DateTime? SubscriptionApprovedAt { get; private set; }
    public DateTime? CancellationReportedAt { get; private set; }


    public User()
    {
        FirstName = string.Empty;
        LastName = string.Empty;
        Status = EUserStatus.Active;
        UserId = Guid.NewGuid();
    }


    public User(CreateUserCommand command)
    {
        ValidateFirstName(command.FirstName);
        ValidateLastName(command.LastName);
        
        UserId = Guid.NewGuid();
        FirstName = command.FirstName;
        LastName = command.LastName;
        Status = command.Status ?? EUserStatus.Active;
        SubscriptionChannelType = command.SubscriptionChannelType;
        JoinedAt = command.JoinedAt;
        SubscriptionApprovedAt = command.SubscriptionApprovedAt;
        CancellationReportedAt = command.CancellationReportedAt;
        
        ValidateBusinessRules();
    }

    private static void ValidateFirstName(string firstName)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentException("First name cannot be null, empty, or whitespace.");
        
        if (firstName.Length < 4 || firstName.Length > 40)
            throw new ArgumentException("First name must be between 4 and 40 characters.");
    }


    private static void ValidateLastName(string lastName)
    {
        if (string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentException("Last name cannot be null, empty, or whitespace.");
        
        if (lastName.Length < 4 || lastName.Length > 40)
            throw new ArgumentException("Last name must be between 4 and 40 characters.");
    }

    /// <summary>
    /// Validates business rules based on the user status.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown when business rules are violated.</exception>
    private void ValidateBusinessRules()
    {
        var statusesRequiringChannelAndJoinedAt = new[] 
        { 
            EUserStatus.Subscribed, 
            EUserStatus.OnHold, 
            EUserStatus.Canceled, 
            EUserStatus.Inactive, 
            EUserStatus.Suspended 
        };
        
        var statusesRequiringApproval = new[] 
        { 
            EUserStatus.Subscribed, 
            EUserStatus.Canceled, 
            EUserStatus.Inactive, 
            EUserStatus.Suspended 
        };

        // Rule: Status Subscribed, OnHold, Canceled, Inactive, or Suspended requires SubscriptionChannelType and JoinedAt
        if (statusesRequiringChannelAndJoinedAt.Contains(Status))
        {
            if (SubscriptionChannelType == null)
                throw new InvalidOperationException($"Status {Status} requires a valid SubscriptionChannelType.");
            
            if (JoinedAt == null)
                throw new InvalidOperationException($"Status {Status} requires a valid JoinedAt date.");
        }

        // Rule: Status Subscribed, Canceled, Inactive, or Suspended requires SubscriptionApprovedAt
        if (statusesRequiringApproval.Contains(Status))
        {
            if (SubscriptionApprovedAt == null)
                throw new InvalidOperationException($"Status {Status} requires a valid SubscriptionApprovedAt date.");
        }

        // Rule: Status Suspended requires CancellationReportedAt
        if (Status == EUserStatus.Suspended)
        {
            if (CancellationReportedAt == null)
                throw new InvalidOperationException("Status Suspended requires a valid CancellationReportedAt date.");
        }
    }
}

