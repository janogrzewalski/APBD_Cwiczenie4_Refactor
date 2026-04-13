namespace LegacyRenewalApp
{
    public interface IInvoicePersistence
    {
        void Save(RenewalInvoice invoice);
    }
}
