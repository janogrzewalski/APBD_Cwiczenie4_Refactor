namespace LegacyRenewalApp
{
    public sealed class LegacyBillingGatewayAdapter : IInvoicePersistence, IEmailSender
    {
        public void Save(RenewalInvoice invoice)
        {
            LegacyBillingGateway.SaveInvoice(invoice);
        }

        public void Send(string email, string subject, string body)
        {
            LegacyBillingGateway.SendEmail(email, subject, body);
        }
    }
}
