using System.Collections.Generic;

namespace LegacyRenewalApp
{
    internal sealed class DiscountCalculator
    {
        private readonly IReadOnlyCollection<IDiscountRule> _discountRules;

        public DiscountCalculator(IReadOnlyCollection<IDiscountRule> discountRules)
        {
            _discountRules = discountRules;
        }

        public DiscountCalculationResult Calculate(RenewalContext context, InvoiceNoteBuilder notes)
        {
            decimal discountAmount = 0m;

            foreach (var discountRule in _discountRules)
            {
                discountAmount += discountRule.Calculate(context, notes);
            }

            decimal subtotalAfterDiscount = context.BaseAmount - discountAmount;
            if (subtotalAfterDiscount < 300m)
            {
                subtotalAfterDiscount = 300m;
                notes.Add("minimum discounted subtotal applied");
            }

            return new DiscountCalculationResult(discountAmount, subtotalAfterDiscount);
        }
    }
}
