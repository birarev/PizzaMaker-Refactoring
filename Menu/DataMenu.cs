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

        private sealed record PizzaIngredients(
            Ingredient Mozzarella,
            Ingredient Pepperoni,
            Ingredient Mushrooms,
            Ingredient Tomatoes,
            Ingredient TomatoSauce,
            Ingredient Ham);

        private sealed record PizzaDoughs(
            Dough Classic,
            Dough Thin,
            Dough Thick);

        private sealed record PizzaBorders(
            Border Cheese,
            Border Sesame);

        private void InitializeOrders(
            Pizza margherita,
            Pizza pepperoni,
            Pizza hamAndMushrooms)
        {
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

        private PizzaBorders InitializeBorders()
        {
            var cheeseBorder = new Border("Сырный", 169);
            var sesameBorder = new Border("С кунжутом", 129);

            _borders.Add(cheeseBorder);
            _borders.Add(sesameBorder);

            return new PizzaBorders(cheeseBorder, sesameBorder);
        }

        private PizzaDoughs InitializeDoughs()
        {
            var classicDough = new Dough("Классическая", 400);
            var thinDough = new Dough("Тонкая", 400);
            var thickDough = new Dough("Толстая", 420);
            var blackDough = new Dough("Чёрная", 440);

            _doughs.AddRange(new[]
            {
                classicDough,
                thinDough,
                thickDough,
                blackDough
            });

            return new PizzaDoughs(classicDough, thinDough, thickDough);
        }

        private PizzaIngredients InitializeIngredients()
        {
            var mozzarella = new Ingredient("Сыр Моцарелла", 229);
            var pepperoniIngredient = new Ingredient("Пепперони", 229);
            var mushrooms = new Ingredient("Шампиньоны", 219);
            var tomatoes = new Ingredient("Помидоры", 219);
            var tomatoSauce = new Ingredient("Томатный соус", 79);
            var ham = new Ingredient("Ветчина", 159);

            _ingredients.AddRange(new[]
            {
                mozzarella,
                pepperoniIngredient,
                mushrooms,
                tomatoes,
                tomatoSauce,
                ham
            });

            return new PizzaIngredients(
                mozzarella,
                pepperoniIngredient,
                mushrooms,
                tomatoes,
                tomatoSauce,
                ham);
        }

        private (Pizza margherita, Pizza pepperoni, Pizza hamAndMushrooms) InitializePizzas(
            PizzaIngredients ingredients,
            PizzaDoughs doughs,
            PizzaBorders borders)
        {
            var margherita = new Pizza("Маргарита", doughs.Classic);
            margherita.AddIngredient(ingredients.Mozzarella);
            margherita.AddIngredient(ingredients.Tomatoes);
            margherita.AddIngredient(ingredients.TomatoSauce);
            borders.Cheese.CompatiblePizzas.Add(margherita);
            _pizzas.Add(margherita);

            var pepperoni = new Pizza("Пепперони", doughs.Thin);
            pepperoni.AddIngredient(ingredients.Mozzarella);
            pepperoni.AddIngredient(ingredients.Pepperoni);
            pepperoni.AddIngredient(ingredients.TomatoSauce);
            borders.Cheese.CompatiblePizzas.Add(pepperoni);
            borders.Sesame.CompatiblePizzas.Add(pepperoni);
            _pizzas.Add(pepperoni);

            var hamAndMushrooms = new Pizza("Ветчина и грибы", doughs.Thick);
            hamAndMushrooms.AddIngredient(ingredients.Mozzarella);
            hamAndMushrooms.AddIngredient(ingredients.Mushrooms);
            hamAndMushrooms.AddIngredient(ingredients.TomatoSauce);
            hamAndMushrooms.AddIngredient(ingredients.Ham);
            _pizzas.Add(hamAndMushrooms);

            return (margherita, pepperoni, hamAndMushrooms);
        }

        protected virtual void InitializeData()
        {
            var ingredients = InitializeIngredients();
            var doughs = InitializeDoughs();
            var borders = InitializeBorders();

            var (margherita, pepperoni, hamAndMushrooms) =
                InitializePizzas(ingredients, doughs, borders);

            InitializeOrders(margherita, pepperoni, hamAndMushrooms);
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