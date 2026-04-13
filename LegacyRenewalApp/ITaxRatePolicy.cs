namespace LegacyRenewalApp
{
    internal interface ITaxRatePolicy
    {
        bool CanHandle(string country);
        decimal Rate { get; }
    }
}
