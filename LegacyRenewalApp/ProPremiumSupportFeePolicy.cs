namespace LegacyRenewalApp
{
    internal sealed class ProPremiumSupportFeePolicy : IPremiumSupportFeePolicy
    {
        public bool CanHandle(string normalizedPlanCode) => normalizedPlanCode == "PRO";
        public decimal GetFee() => 400m;
    }
}
