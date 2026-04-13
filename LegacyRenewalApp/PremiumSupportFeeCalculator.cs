using System.Collections.Generic;

namespace LegacyRenewalApp
{
    internal sealed class PremiumSupportFeeCalculator
    {
        private readonly IReadOnlyCollection<IPremiumSupportFeePolicy> _policies;

        public PremiumSupportFeeCalculator(IReadOnlyCollection<IPremiumSupportFeePolicy> policies)
        {
            _policies = policies;
        }

        public decimal Calculate(RenewalContext context, InvoiceNoteBuilder notes)
        {
            if (!context.Request.IncludePremiumSupport)
            {
                return 0m;
            }

            foreach (var policy in _policies)
            {
                if (policy.CanHandle(context.NormalizedPlanCode))
                {
                    notes.Add("premium support included");
                    return policy.GetFee();
                }
            }

            notes.Add("premium support included");
            return 0m;
        }
    }
}
