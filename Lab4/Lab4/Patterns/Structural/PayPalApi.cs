using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4.Patterns.Structural
{
    public class PayPalApi
    {
        public void MakePayment(double amount)
        {
            Console.WriteLine($"PayPal: Processing payment of {amount} USD");
        }
    }
}
