using PizzaMaker.Enums;
using PizzaMaker.Interfaces;

namespace PizzaMaker.Models
{
    public class Pizza : Entity, ICloneable<Pizza>, PizzaMaker.Interfaces.IEquatable<Pizza>
    {
        private Dough _dough;
        private List<Ingredient> _ingredients = new List<Ingredient>();

        public string Name { get; set; }

        public Dough Dough
        {
            get => _dough;
            set => _dough = value ?? throw new ArgumentNullException("Основа обязательна для пиццы");
        }

        public List<Ingredient> Ingredients
        {
            get => _ingredients;
            set => _ingredients = value ?? new List<Ingredient>();
        }

        public Border Border { get; set; }
        public PizzaSize Size { get; set; } = PizzaSize.Medium;

        public decimal BasePrice => Dough.Price + Ingredients.Sum(i => i.Price) + (Border?.Price ?? 0);

        protected decimal GetSizeMultiplier()
        {
            return Size switch
            {
                PizzaSize.Small => 0.7m,
                PizzaSize.Medium => 1.0m,
                PizzaSize.Large => 1.3m,
                _ => 1.0m
            };
        }

        public virtual decimal Price
        {
            get
            {
                return BasePrice * GetSizeMultiplier();
            }
        }

        public Pizza(string name, Dough dough)
        {
            Name = name;
            Dough = dough;
        }

        public void AddIngredient(Ingredient ingredient, bool doubleIngredient = false)
        {
            if (ingredient == null) return;

            Ingredients.Add(ingredient);
            if (doubleIngredient)
            {
                Ingredients.Add(ingredient.Clone());
            }
        }

        public void RemoveIngredient(Ingredient ingredient)
        {
            Ingredients.RemoveAll(i => i.Equals(ingredient));
        }

        public void SetBorder(Border border)
        {
            Border = border?.Clone();
        }

        public Pizza Clone()
        {
            var clone = new Pizza(Name, Dough.Clone())
            {
                Ingredients = Ingredients.Select(i => i.Clone()).ToList(),
                Border = Border?.Clone(),
                Size = Size
            };
            return clone;
        }

        public bool Equals(Pizza other) => base.Equals(other);

        public override string ToString()
        {
            var ingredients = string.Join(", ", Ingredients.Select(i => i.Name).Distinct());
            return $"{Name} ({Size}): {Dough.Name}, {ingredients}" + (Border != null ? $", бортик: {Border.Name}" : "") + $" - {Price} руб.";
        }
    }
}