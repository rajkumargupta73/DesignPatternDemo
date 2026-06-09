using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignPatternDemo.Factory
{
    public class StripePayment : IPayment
    {
        public void Pay(decimal amount)
        {
            Console.WriteLine($"Processing Stripe payment of {amount:C}");
        }    
    }
}
