using System;

namespace StrategyPatternExample.Strategies
{
    public class PixPayment : IPaymentStrategy
    {
        public void Pay(double amount)
        {
            Console.WriteLine($"Pagamento de R$ {amount} via Pix.");
        }
    }
}