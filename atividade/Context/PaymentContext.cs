using StrategyPatternExample.Strategies;

namespace StrategyPatternExample.Context
{
    public class PaymentContext
    {
        private IPaymentStrategy _strategy;

        public void SetStrategy(IPaymentStrategy strategy)
        {
            _strategy = strategy;
        }

        public void ExecutePayment(double amount)
        {
            _strategy.Pay(amount);
        }
    }
}