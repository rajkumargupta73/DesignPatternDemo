using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignPatternDemo.Factory
{
    public class PaymentFactory
    {
        public static IPayment Create(string type)
        {
            return type switch
            {
                "PayPal" => new PayPalPayment(),
                "Stripe" => new StripePayment(),
                _ => throw new Exception()
            };
        }
    }
}
