namespace LegacyRenewalApp
{
    internal sealed class SeatCountDiscountRule : IDiscountRule
    {
        public decimal Calculate(RenewalContext context, InvoiceNoteBuilder notes)
        {
            if (context.Request.SeatCount >= 50)
            {
                notes.Add("large team discount");
                return context.BaseAmount * 0.12m;
            }

            if (context.Request.SeatCount >= 20)
            {
                notes.Add("medium team discount");
                return context.BaseAmount * 0.08m;
            }

            if (context.Request.SeatCount >= 10)
            {
                notes.Add("small team discount");
                return context.BaseAmount * 0.04m;
            }

            return 0m;
        }
    }
}
