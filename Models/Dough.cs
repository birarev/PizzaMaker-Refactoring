using PizzaMaker.Interfaces;

namespace PizzaMaker.Models
{
    public class Dough : Entity, ICloneable<Dough>, PizzaMaker.Interfaces.IEquatable<Dough>
    {
        private static decimal _classicPrice;
        private decimal _price;

        public string Name { get; set; }

        public decimal Price
        {
            get => _price;
            set
            {
                if (Name != "Классическая" && value > _classicPrice * 1.2m)
                {
                    throw new ArgumentException("Цена не может превышать классическую на 20%");
                }
                _price = value;

                if (Name == "Классическая")
                {
                    _classicPrice = value;
                }
            }
        }

        public Dough(string name, decimal price)
        {
            Name = name;
            Price = price;
        }

        public Dough Clone() => new Dough(Name, Price);

        public bool Equals(Dough other) => base.Equals(other);

        public override string ToString() => $"{Name} - {Price} руб.";
    }
}