namespace PersonJSONCore
{
 
    public enum EditResult
    {
        Success,
        FailedToRemove,
        FailedToAdd,
        UnknownError,
    }

    public enum PersonType
    {
        Client,
        ReferredBy,
        ITPartner,
        CCPartner,
        Other,
    }
    public record Person
    {
        public required string? firstName { get; init; }
        public required string? lastName { get; init; }
        public required PersonType? PersonType { get; init; }
        public required string? Email { get; init; }
    }
}