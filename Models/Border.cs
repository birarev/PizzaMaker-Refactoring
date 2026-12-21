using PizzaMaker.Interfaces;

namespace PizzaMaker.Models
{
    public class Border : Entity, ICloneable<Border>, PizzaMaker.Interfaces.IEquatable<Border>
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        private readonly List<Pizza> _compatiblePizzas = new();
        public IReadOnlyList<Pizza> CompatiblePizzas => _compatiblePizzas.AsReadOnly();

        public void AddCompatiblePizza(Pizza pizza)
        {
            if (pizza == null)
                throw new ArgumentNullException(nameof(pizza));

            if (!_compatiblePizzas.Contains(pizza))
                _compatiblePizzas.Add(pizza);
        }

        public void RemoveCompatiblePizza(Pizza pizza)
        {
            _compatiblePizzas.Remove(pizza);
        }

        public void ClearCompatiblePizzas()
        {
            _compatiblePizzas.Clear();
        }

        public bool IsCompatibleWith(Pizza pizza)
        {
            return _compatiblePizzas.Count == 0 || _compatiblePizzas.Contains(pizza);
        }

        public Border(string name, decimal price)
        {
            Name = name;
            Price = price;
        }

        public Border Clone()
        {
            var clone = new Border(Name, Price);
            clone._compatiblePizzas.AddRange(_compatiblePizzas);
            return clone;
        }

        public bool Equals(Border other) => base.Equals(other);

        public override string ToString() => $"{Name} - {Price} руб.";
    }
}