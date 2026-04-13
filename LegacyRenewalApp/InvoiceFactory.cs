using System;

namespace LegacyRenewalApp
{
    internal sealed class InvoiceFactory
    {
        public RenewalInvoice Create(
            RenewalContext context,
            decimal discountAmount,
            decimal supportFee,
            decimal paymentFee,
            decimal taxAmount,
            decimal finalAmount,
            string notes)
        {
            return new RenewalInvoice
            {
                InvoiceNumber = $"INV-{DateTime.UtcNow:yyyyMMdd}-{context.Request.CustomerId}-{context.NormalizedPlanCode}",
                CustomerName = context.Customer.FullName,
                PlanCode = context.NormalizedPlanCode,
                PaymentMethod = context.NormalizedPaymentMethod,
                SeatCount = context.Request.SeatCount,
                BaseAmount = Math.Round(context.BaseAmount, 2, MidpointRounding.AwayFromZero),
                DiscountAmount = Math.Round(discountAmount, 2, MidpointRounding.AwayFromZero),
                SupportFee = Math.Round(supportFee, 2, MidpointRounding.AwayFromZero),
                PaymentFee = Math.Round(paymentFee, 2, MidpointRounding.AwayFromZero),
                TaxAmount = Math.Round(taxAmount, 2, MidpointRounding.AwayFromZero),
                FinalAmount = Math.Round(finalAmount, 2, MidpointRounding.AwayFromZero),
                Notes = notes,
                GeneratedAt = DateTime.UtcNow
            };
        }
    }
}
