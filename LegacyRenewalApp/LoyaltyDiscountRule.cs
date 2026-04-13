namespace LegacyRenewalApp
{
    internal sealed class LoyaltyDiscountRule : IDiscountRule
    {
        public decimal Calculate(RenewalContext context, InvoiceNoteBuilder notes)
        {
            if (context.Customer.YearsWithCompany >= 5)
            {
                notes.Add("long-term loyalty discount");
                return context.BaseAmount * 0.07m;
            }

            if (context.Customer.YearsWithCompany >= 2)
            {
                notes.Add("basic loyalty discount");
                return context.BaseAmount * 0.03m;
            }

            return 0m;
        }
    }
}
