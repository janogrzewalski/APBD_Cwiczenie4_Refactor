namespace LegacyRenewalApp
{
    internal sealed class InvoicePaymentFeePolicy : IPaymentFeePolicy
    {
        public bool CanHandle(string normalizedPaymentMethod) => normalizedPaymentMethod == "INVOICE";
        public decimal Calculate(decimal amountBase) => 0m;
        public string Note => "invoice payment";
    }
}
