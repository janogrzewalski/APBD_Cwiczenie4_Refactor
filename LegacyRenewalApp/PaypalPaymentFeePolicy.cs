namespace LegacyRenewalApp
{
    internal sealed class PaypalPaymentFeePolicy : IPaymentFeePolicy
    {
        public bool CanHandle(string normalizedPaymentMethod) => normalizedPaymentMethod == "PAYPAL";
        public decimal Calculate(decimal amountBase) => amountBase * 0.035m;
        public string Note => "paypal fee";
    }
}
