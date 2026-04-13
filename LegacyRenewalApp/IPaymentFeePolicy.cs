namespace LegacyRenewalApp
{
    internal interface IPaymentFeePolicy
    {
        bool CanHandle(string normalizedPaymentMethod);
        decimal Calculate(decimal amountBase);
        string Note { get; }
    }
}
