namespace LegacyRenewalApp
{
    internal sealed class EnterprisePremiumSupportFeePolicy : IPremiumSupportFeePolicy
    {
        public bool CanHandle(string normalizedPlanCode) => normalizedPlanCode == "ENTERPRISE";
        public decimal GetFee() => 700m;
    }
}
