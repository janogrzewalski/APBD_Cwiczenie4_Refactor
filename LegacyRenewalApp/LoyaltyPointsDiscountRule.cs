namespace LegacyRenewalApp
{
    internal sealed class LoyaltyPointsDiscountRule : IDiscountRule
    {
        public decimal Calculate(RenewalContext context, InvoiceNoteBuilder notes)
        {
            if (!context.Request.UseLoyaltyPoints || context.Customer.LoyaltyPoints <= 0)
            {
                return 0m;
            }

            int pointsToUse = context.Customer.LoyaltyPoints > 200 ? 200 : context.Customer.LoyaltyPoints;
            notes.Add($"loyalty points used: {pointsToUse}");
            return pointsToUse;
        }
    }
}
