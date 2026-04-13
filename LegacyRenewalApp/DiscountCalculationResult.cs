namespace LegacyRenewalApp
{
    internal sealed class DiscountCalculationResult
    {
        public decimal DiscountAmount { get; }
        public decimal SubtotalAfterDiscount { get; }

        public DiscountCalculationResult(decimal discountAmount, decimal subtotalAfterDiscount)
        {
            DiscountAmount = discountAmount;
            SubtotalAfterDiscount = subtotalAfterDiscount;
        }
    }
}
