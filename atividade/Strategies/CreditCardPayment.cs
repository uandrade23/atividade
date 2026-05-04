using System;

namespace StrategyPatternExample.Strategies
{
    public class CreditCardPayment : IPaymentStrategy
    {
        public void Pay(double amount)
        {
            Console.WriteLine($"Pagamento de R$ {amount} com Cartão de Crédito.");
        }
    }
}