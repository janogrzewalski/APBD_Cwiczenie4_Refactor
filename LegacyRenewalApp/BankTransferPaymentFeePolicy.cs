namespace LegacyRenewalApp
{
    internal sealed class BankTransferPaymentFeePolicy : IPaymentFeePolicy
    {
        public bool CanHandle(string normalizedPaymentMethod) => normalizedPaymentMethod == "BANK_TRANSFER";
        public decimal Calculate(decimal amountBase) => amountBase * 0.01m;
        public string Note => "bank transfer fee";
    }
}
