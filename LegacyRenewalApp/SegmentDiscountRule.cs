namespace LegacyRenewalApp
{
    internal sealed class SegmentDiscountRule : IDiscountRule
    {
        public decimal Calculate(RenewalContext context, InvoiceNoteBuilder notes)
        {
            if (context.Customer.Segment == "Silver")
            {
                notes.Add("silver discount");
                return context.BaseAmount * 0.05m;
            }

            if (context.Customer.Segment == "Gold")
            {
                notes.Add("gold discount");
                return context.BaseAmount * 0.10m;
            }

            if (context.Customer.Segment == "Platinum")
            {
                notes.Add("platinum discount");
                return context.BaseAmount * 0.15m;
            }

            if (context.Customer.Segment == "Education" && context.Plan.IsEducationEligible)
            {
                notes.Add("education discount");
                return context.BaseAmount * 0.20m;
            }

            return 0m;
        }
    }
}
