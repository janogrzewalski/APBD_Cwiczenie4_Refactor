namespace LegacyRenewalApp
{
    internal interface IDiscountRule
    {
        decimal Calculate(RenewalContext context, InvoiceNoteBuilder notes);
    }
}
