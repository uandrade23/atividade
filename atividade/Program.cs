using StrategyPatternExample.Context;
using StrategyPatternExample.Strategies;

class Program
{
    static void Main(string[] args)
    {
        var context = new PaymentContext();

        context.SetStrategy(new CreditCardPayment());
        context.ExecutePayment(150);

        context.SetStrategy(new PixPayment());
        context.ExecutePayment(300);
    }
}