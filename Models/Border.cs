using PizzaMaker.Interfaces;

namespace PizzaMaker.Models
{
    public class Border : Entity, ICloneable<Border>, PizzaMaker.Interfaces.IEquatable<Border>
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public List<Pizza> CompatiblePizzas { get; set; } = new List<Pizza>();

        public Border(string name, decimal price)
        {
            Name = name;
            Price = price;
        }

        public Border Clone()
        {
            var clone = new Border(Name, Price);
            clone.CompatiblePizzas = new List<Pizza>(CompatiblePizzas);
            return clone;
        }

        public bool Equals(Border other) => base.Equals(other);

        public override string ToString() => $"{Name} - {Price} руб.";
    }
}