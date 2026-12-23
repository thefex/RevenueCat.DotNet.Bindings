namespace Sample.Core.Services;

public interface IRevenueCatService
{
    Task<bool> IsPremiumAsync();

    /// <summary>Identifiers of the offerings configured in the RevenueCat dashboard.</summary>
    Task<IReadOnlyList<string>> GetOfferingIdsAsync();
}
