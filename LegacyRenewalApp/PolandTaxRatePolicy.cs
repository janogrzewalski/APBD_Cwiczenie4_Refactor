namespace LegacyRenewalApp
{
    internal sealed class PolandTaxRatePolicy : ITaxRatePolicy
    {
        public bool CanHandle(string country) => country == "Poland";
        public decimal Rate => 0.23m;
    }
}
