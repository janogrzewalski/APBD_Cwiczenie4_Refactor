namespace LegacyRenewalApp
{
    internal sealed class NotificationService
    {
        private readonly IEmailSender _emailSender;

        public NotificationService(IEmailSender emailSender)
        {
            _emailSender = emailSender;
        }

        public void SendInvoiceReadyNotification(Customer customer, RenewalInvoice invoice, string normalizedPlanCode)
        {
            if (string.IsNullOrWhiteSpace(customer.Email))
            {
                return;
            }

            string subject = "Subscription renewal invoice";
            string body =
                $"Hello {customer.FullName}, your renewal for plan {normalizedPlanCode} " +
                $"has been prepared. Final amount: {invoice.FinalAmount:F2}.";

            _emailSender.Send(customer.Email, subject, body);
        }
    }
}
