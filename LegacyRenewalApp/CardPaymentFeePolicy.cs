namespace LegacyRenewalApp
{
    internal sealed class CardPaymentFeePolicy : IPaymentFeePolicy
    {
        public bool CanHandle(string normalizedPaymentMethod) => normalizedPaymentMethod == "CARD";
        public decimal Calculate(decimal amountBase) => amountBase * 0.02m;
        public string Note => "card payment fee";
    }
}
