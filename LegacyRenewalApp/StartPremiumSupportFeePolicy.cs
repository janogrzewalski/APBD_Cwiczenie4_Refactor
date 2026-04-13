namespace LegacyRenewalApp
{
    internal sealed class StartPremiumSupportFeePolicy : IPremiumSupportFeePolicy
    {
        public bool CanHandle(string normalizedPlanCode) => normalizedPlanCode == "START";
        public decimal GetFee() => 250m;
    }
}
