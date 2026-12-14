using PizzaMaker.Interfaces;

namespace PizzaMaker.Models
{
    public class Ingredient : Entity, ICloneable<Ingredient>, PizzaMaker.Interfaces.IEquatable<Ingredient>
    {
        public string Name { get; set; }
        public decimal Price { get; set; }

        public Ingredient(string name, decimal price)
        {
            Name = name;
            Price = price;
        }

        public Ingredient Clone() => new Ingredient(Name, Price);

        public bool Equals(Ingredient other) => base.Equals(other);

        public override string ToString() => $"{Name} - {Price} руб.";
    }
}