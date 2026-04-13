namespace LegacyRenewalApp
{
    internal interface IPremiumSupportFeePolicy
    {
        bool CanHandle(string normalizedPlanCode);
        decimal GetFee();
    }
}
