namespace LegacyRenewalApp
{
    internal sealed class CzechRepublicTaxRatePolicy : ITaxRatePolicy
    {
        public bool CanHandle(string country) => country == "Czech Republic";
        public decimal Rate => 0.21m;
    }
}
