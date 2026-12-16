using PizzaMaker.Enums;

namespace PizzaMaker.Models
{
    public class CombinedPizza : Pizza
    {
        public Pizza FirstHalf { get; }
        public Pizza SecondHalf { get; }

        public override decimal Price => 
            (FirstHalf.BasePrice + SecondHalf.BasePrice) / 2 * GetSizeMultiplier();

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