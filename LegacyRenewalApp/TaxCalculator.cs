using System.Collections.Generic;

namespace LegacyRenewalApp
{
    internal sealed class TaxCalculator
    {
        private readonly IReadOnlyCollection<ITaxRatePolicy> _policies;
        private const decimal DefaultTaxRate = 0.20m;

        public TaxCalculator(IReadOnlyCollection<ITaxRatePolicy> policies)
        {
            _policies = policies;
        }

        public decimal Calculate(RenewalContext context, decimal subtotalAfterDiscount, decimal supportFee, decimal paymentFee)
        {
            decimal taxBase = subtotalAfterDiscount + supportFee + paymentFee;
            decimal taxRate = DefaultTaxRate;

            foreach (var policy in _policies)
            {
                if (policy.CanHandle(context.Customer.Country))
                {
                    taxRate = policy.Rate;
                    break;
                }
            }

            return taxBase * taxRate;
        }
    }
}
