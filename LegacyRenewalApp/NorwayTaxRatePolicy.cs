namespace LegacyRenewalApp
{
    internal sealed class NorwayTaxRatePolicy : ITaxRatePolicy
    {
        public bool CanHandle(string country) => country == "Norway";
        public decimal Rate => 0.25m;
    }
}
