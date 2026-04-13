using System;

namespace LegacyRenewalApp
{
    public class SubscriptionRenewalService
    {
        private readonly RenewalRequestValidator _requestValidator;
        private readonly ICustomerRepository _customerRepository;
        private readonly ISubscriptionPlanRepository _subscriptionPlanRepository;
        private readonly DiscountCalculator _discountCalculator;
        private readonly PremiumSupportFeeCalculator _premiumSupportFeeCalculator;
        private readonly PaymentFeeCalculator _paymentFeeCalculator;
        private readonly TaxCalculator _taxCalculator;
        private readonly InvoiceFactory _invoiceFactory;
        private readonly IInvoicePersistence _invoicePersistence;
        private readonly NotificationService _notificationService;

        public SubscriptionRenewalService()
            : this(
                new RenewalRequestValidator(),
                new CustomerRepository(),
                new SubscriptionPlanRepository(),
                new DiscountCalculator(new IDiscountRule[]
                {
                    new SegmentDiscountRule(),
                    new LoyaltyDiscountRule(),
                    new SeatCountDiscountRule(),
                    new LoyaltyPointsDiscountRule()
                }),
                new PremiumSupportFeeCalculator(new IPremiumSupportFeePolicy[]
                {
                    new StartPremiumSupportFeePolicy(),
                    new ProPremiumSupportFeePolicy(),
                    new EnterprisePremiumSupportFeePolicy()
                }),
                new PaymentFeeCalculator(new IPaymentFeePolicy[]
                {
                    new CardPaymentFeePolicy(),
                    new BankTransferPaymentFeePolicy(),
                    new PaypalPaymentFeePolicy(),
                    new InvoicePaymentFeePolicy()
                }),
                new TaxCalculator(new ITaxRatePolicy[]
                {
                    new PolandTaxRatePolicy(),
                    new GermanyTaxRatePolicy(),
                    new CzechRepublicTaxRatePolicy(),
                    new NorwayTaxRatePolicy()
                }),
                new InvoiceFactory(),
                new LegacyBillingGatewayAdapter(),
                new NotificationService(new LegacyBillingGatewayAdapter()))
        {
        }

        internal SubscriptionRenewalService(
            RenewalRequestValidator requestValidator,
            ICustomerRepository customerRepository,
            ISubscriptionPlanRepository subscriptionPlanRepository,
            DiscountCalculator discountCalculator,
            PremiumSupportFeeCalculator premiumSupportFeeCalculator,
            PaymentFeeCalculator paymentFeeCalculator,
            TaxCalculator taxCalculator,
            InvoiceFactory invoiceFactory,
            IInvoicePersistence invoicePersistence,
            NotificationService notificationService)
        {
            _requestValidator = requestValidator;
            _customerRepository = customerRepository;
            _subscriptionPlanRepository = subscriptionPlanRepository;
            _discountCalculator = discountCalculator;
            _premiumSupportFeeCalculator = premiumSupportFeeCalculator;
            _paymentFeeCalculator = paymentFeeCalculator;
            _taxCalculator = taxCalculator;
            _invoiceFactory = invoiceFactory;
            _invoicePersistence = invoicePersistence;
            _notificationService = notificationService;
        }

        public RenewalInvoice CreateRenewalInvoice(
            int customerId,
            string planCode,
            int seatCount,
            string paymentMethod,
            bool includePremiumSupport,
            bool useLoyaltyPoints)
        {
            var request = new RenewalRequest(
                customerId,
                planCode,
                seatCount,
                paymentMethod,
                includePremiumSupport,
                useLoyaltyPoints);

            _requestValidator.Validate(request);

            var customer = _customerRepository.GetById(request.CustomerId);
            if (!customer.IsActive)
            {
                throw new InvalidOperationException("Inactive customers cannot renew subscriptions");
            }

            var plan = _subscriptionPlanRepository.GetByCode(request.PlanCode.Trim().ToUpperInvariant());
            var context = new RenewalContext(request, customer, plan);
            var notes = new InvoiceNoteBuilder();

            var discountResult = _discountCalculator.Calculate(context, notes);
            decimal supportFee = _premiumSupportFeeCalculator.Calculate(context, notes);
            decimal paymentFee = _paymentFeeCalculator.Calculate(context, discountResult.SubtotalAfterDiscount, supportFee, notes);
            decimal taxAmount = _taxCalculator.Calculate(context, discountResult.SubtotalAfterDiscount, supportFee, paymentFee);

            decimal taxBase = discountResult.SubtotalAfterDiscount + supportFee + paymentFee;
            decimal finalAmount = taxBase + taxAmount;

            if (finalAmount < 500m)
            {
                finalAmount = 500m;
                notes.Add("minimum invoice amount applied");
            }

            var invoice = _invoiceFactory.Create(
                context,
                discountResult.DiscountAmount,
                supportFee,
                paymentFee,
                taxAmount,
                finalAmount,
                notes.Build());

            _invoicePersistence.Save(invoice);
            _notificationService.SendInvoiceReadyNotification(customer, invoice, context.NormalizedPlanCode);

            return invoice;
        }
    }
}
