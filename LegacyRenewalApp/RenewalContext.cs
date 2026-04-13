namespace LegacyRenewalApp
{
    internal sealed class RenewalContext
    {
        public RenewalRequest Request { get; }
        public Customer Customer { get; }
        public SubscriptionPlan Plan { get; }
        public string NormalizedPlanCode { get; }
        public string NormalizedPaymentMethod { get; }
        public decimal BaseAmount { get; }

        public RenewalContext(RenewalRequest request, Customer customer, SubscriptionPlan plan)
        {
            Request = request;
            Customer = customer;
            Plan = plan;
            NormalizedPlanCode = request.PlanCode.Trim().ToUpperInvariant();
            NormalizedPaymentMethod = request.PaymentMethod.Trim().ToUpperInvariant();
            BaseAmount = (plan.MonthlyPricePerSeat * request.SeatCount * 12m) + plan.SetupFee;
        }
    }
}
