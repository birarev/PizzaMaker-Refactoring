using PizzaMaker.Enums;

namespace PizzaMaker.Models
{
    public class CombinedPizza : Pizza
    {
        public Pizza FirstHalf { get; }
        public Pizza SecondHalf { get; }

        public override decimal Price => (FirstHalf.BasePrice + SecondHalf.BasePrice) / 2 * (Size switch
        {
            PizzaSize.Small => 0.7m,
            PizzaSize.Medium => 1.0m,
            PizzaSize.Large => 1.3m,
            _ => 1.0m
        });

        public CombinedPizza(Pizza firstHalf, Pizza secondHalf)
            : base($"Комбинированная: {firstHalf.Name} + {secondHalf.Name}", firstHalf.Dough)
        {
            FirstHalf = firstHalf.Clone();
            SecondHalf = secondHalf.Clone();
            Size = firstHalf.Size;
        }

        public override string ToString()
        {
            return $"{Name} ({Size}): половина {FirstHalf.Name} и половина {SecondHalf.Name} - {Price} руб.";
        }
    }
}