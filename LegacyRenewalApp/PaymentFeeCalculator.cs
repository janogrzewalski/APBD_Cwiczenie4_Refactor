using System;
using System.Collections.Generic;

namespace LegacyRenewalApp
{
    internal sealed class PaymentFeeCalculator
    {
        private readonly IReadOnlyCollection<IPaymentFeePolicy> _policies;

        public PaymentFeeCalculator(IReadOnlyCollection<IPaymentFeePolicy> policies)
        {
            _policies = policies;
        }

        public decimal Calculate(RenewalContext context, decimal subtotalAfterDiscount, decimal supportFee, InvoiceNoteBuilder notes)
        {
            decimal amountBase = subtotalAfterDiscount + supportFee;

            foreach (var policy in _policies)
            {
                if (policy.CanHandle(context.NormalizedPaymentMethod))
                {
                    notes.Add(policy.Note);
                    return policy.Calculate(amountBase);
                }
            }

            throw new ArgumentException("Unsupported payment method");
        }
    }
}
