namespace LegacyRenewalApp
{
    internal sealed class GermanyTaxRatePolicy : ITaxRatePolicy
    {
        public bool CanHandle(string country) => country == "Germany";
        public decimal Rate => 0.19m;
    }
}
