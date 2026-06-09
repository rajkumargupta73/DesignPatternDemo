using DesignPatternDemo.Factory;

namespace DesignPatternDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Singleton Pattern Demo
            LoggerSingleton logger1 = LoggerSingleton.Instance;
            logger1.Log("This is the first log message.");
            logger1.Log("This is the second log message.");
            logger1.Log("This is the third log message.");

            // Factory Pattern Demo
            var payment1 = PaymentFactory.Create("Stripe");
            payment1.Pay(100.00m);
        }
    }
}
