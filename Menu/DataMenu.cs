using PizzaMaker.Models;

namespace PizzaMaker.Menu
{
    public class DataMenu
    {
        protected readonly List<Ingredient> _ingredients = new();
        protected readonly List<Dough> _doughs = new();
        protected readonly List<Border> _borders = new();
        protected readonly List<Pizza> _pizzas = new();
        protected readonly List<Order> _orders = new();

        public DataMenu()
        {
            InitializeData();
        }

        protected virtual void InitializeData()
        {
            _ingredients.Add(new Ingredient("Сыр Моцарелла", 229));
            _ingredients.Add(new Ingredient("Пепперони", 229));
            _ingredients.Add(new Ingredient("Шампиньоны", 219));
            _ingredients.Add(new Ingredient("Помидоры", 219));
            _ingredients.Add(new Ingredient("Томатный соус", 79));
            _ingredients.Add(new Ingredient("Ветчина", 159));

            _doughs.Add(new Dough("Классическая", 400));
            _doughs.Add(new Dough("Тонкая", 400));
            _doughs.Add(new Dough("Толстая", 420));
            _doughs.Add(new Dough("Чёрная", 440));

            var cheeseBorder = new Border("Сырный", 169);
            var sesameBorder = new Border("С кунжутом", 129);
            _borders.Add(cheeseBorder);
            _borders.Add(sesameBorder);

            var margherita = new Pizza("Маргарита", _doughs[0]);
            margherita.AddIngredient(_ingredients[0]); // Сыр
            margherita.AddIngredient(_ingredients[3]); // Помидоры
            margherita.AddIngredient(_ingredients[4]); // Соус
            cheeseBorder.CompatiblePizzas.Add(margherita);
            _pizzas.Add(margherita);

            var pepperoni = new Pizza("Пепперони", _doughs[1]);
            pepperoni.AddIngredient(_ingredients[0]); // Сыр
            pepperoni.AddIngredient(_ingredients[1]); // Пепперони
            pepperoni.AddIngredient(_ingredients[4]); // Соус
            cheeseBorder.CompatiblePizzas.Add(pepperoni);
            sesameBorder.CompatiblePizzas.Add(pepperoni);
            _pizzas.Add(pepperoni);

            var hamAndMushrooms = new Pizza("Ветчина и грибы", _doughs[2]);
            hamAndMushrooms.AddIngredient(_ingredients[0]); // Сыр
            hamAndMushrooms.AddIngredient(_ingredients[2]); // Шампиньоны
            hamAndMushrooms.AddIngredient(_ingredients[4]); // Соус
            hamAndMushrooms.AddIngredient(_ingredients[5]); //Ветчина
            _pizzas.Add(hamAndMushrooms);

            _orders.Add(new Order
            {
                Pizzas = new List<Pizza> { margherita, hamAndMushrooms },
                Comment = "Сегодняшний заказ",
                OrderTime = DateTime.Now
            });

            _orders.Add(new Order
            {
                Pizzas = new List<Pizza> { pepperoni },
                Comment = "Вчерашний заказ",
                OrderTime = DateTime.Now.AddDays(-1)
            });

            _orders.Add(new Order
            {
                Pizzas = new List<Pizza> { margherita, pepperoni },
                Comment = "Заказ недельной давности",
                OrderTime = DateTime.Now.AddDays(-7)
            });

            _orders.Add(new Order
            {
                Pizzas = new List<Pizza> { margherita, pepperoni, hamAndMushrooms },
                Comment = "Отложенный заказ",
                OrderTime = DateTime.Now,
                ScheduledTime = DateTime.Now.AddDays(2).AddHours(3)
            });

        }

        protected void DisplayItems<T>(List<T> items, string description) where T : class
        {
            Console.Clear();
            if (items.Count == 0)
            {
                Console.WriteLine($"Нет {description}");
            }
            else
            {
                Console.WriteLine($"Список {description}:");
                for (int i = 0; i < items.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {items[i]}");
                }
            }
            Console.ReadKey();
        }

        protected void DeleteItem<T>(
            List<T> items,
            string description,
            string successMessage) where T : Entity
        {
            var item = SelectItem(description + " для удаления", items);
            if (item != null)
            {
                items.Remove(item);
                Console.WriteLine(successMessage);
                Console.ReadKey();
            }
        }

        protected T SelectItem<T>(string prompt, List<T> items) where T : class
        {
            if (items.Count == 0)
            {
                Console.WriteLine($"Нет доступных элементов для выбора");
                Console.ReadKey();
                return null;
            }

            while (true)
            {
                Console.WriteLine($"Выберите {prompt}:");
                for (int i = 0; i < items.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {items[i]}");
                }
                Console.WriteLine("0. Отмена");

                Console.Write("Введите номер: ");
                var input = Console.ReadLine();

                if (input == "0")
                    return null;

                if (int.TryParse(input, out int index) && index >= 1 && index <= items.Count)
                {
                    return items[index - 1];
                }

                Console.WriteLine("Неверный ввод");
            }
        }
    }
}