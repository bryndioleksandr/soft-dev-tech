using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4.Patterns.Structural
{
    public class PayPalAdapter : IPayment
    {
        private readonly PayPalApi _payPalApi;

        public PayPalAdapter(PayPalApi api)
        {
            _payPalApi = api;
        }

        public void ProcessPayment(double amount)
        {
            _payPalApi.MakePayment(amount);
        }
    }

    public class StripeAdapter : IPayment
    {
        private readonly StripeApi _stripeApi;

        public StripeAdapter(StripeApi api)
        {
            _stripeApi = api;
        }

        public void ProcessPayment(double amount)
        {
            _stripeApi.Charge(amount);
        }
    }
}
