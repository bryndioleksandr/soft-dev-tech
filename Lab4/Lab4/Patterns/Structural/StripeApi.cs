using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4.Patterns.Structural
{
    public class StripeApi
    {
        public void Charge(double amount)
        {
            Console.WriteLine($"Stripe: Funds withdrawal via Stripe: ${amount} USD.");
        }
    }
}
