using PizzaMaker.Enums;
using PizzaMaker.Models;

namespace PizzaMaker.Menu
{
    public class PizzaMenu : DataMenu 
    {
        public void PizzasMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("            Пиццы            ");
                Console.WriteLine("=============================");
                Console.WriteLine("1. Список пицц");
                Console.WriteLine("2. Добавить пиццу");
                Console.WriteLine("3. Редактировать пиццу");
                Console.WriteLine("4. Удалить пиццу");
                Console.WriteLine("5. Фильтровать пиццы");
                Console.WriteLine("6. Назад");
                Console.Write("Выберите: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        DisplayItems(_pizzas, "пицц");
                        break;
                    case "2":
                        AddPizza();
                        break;
                    case "3":
                        EditPizza();
                        break;
                    case "4":
                        DeletePizza();
                        break;
                    case "5":
                        FilterPizzas();
                        break;
                    case "6":
                        return;
                    default:
                        Console.WriteLine("Неверный выбор!");
                        break;
                }
            }
        }

        private void AddPizza()
        {
            Console.Clear();
            Console.WriteLine("        Добавить пиццу       ");
            Console.WriteLine("=============================");

            Console.WriteLine("1. Обычная пицца");
            Console.WriteLine("2. Комбинированная пицца");

            var choice = Console.ReadLine();
            if (choice == "1")
            {
                Console.Write("Введите название пиццы: ");
                var name = Console.ReadLine();

                var dough = SelectItem("основу", _doughs);
                if (dough == null) return;

                var pizza = new Pizza(name, dough);

                while (true)
                {
                    Console.Clear();
                    Console.WriteLine("     Выберите ингредиенты    ");
                    Console.WriteLine("=============================");

                    var ingredient = SelectItem("ингредиент", _ingredients);
                    if (ingredient == null) break;

                    Console.Write("Удвоить ингредиент? (y/n): ");
                    var doubleIng = Console.ReadLine()?.ToLower() == "y";

                    pizza.AddIngredient(ingredient, doubleIng);
                }

                Console.Write("Добавить бортик? (y/n): ");
                if (Console.ReadLine()?.ToLower() == "y")
                {
                    var border = SelectItem("бортик", _borders);
                    if (border != null)
                    {
                        try
                        {
                            pizza.SetBorder(border);
                        }
                        catch (ArgumentException ex)
                        {
                            Console.WriteLine($"Ошибка: {ex.Message}");
                        }
                    }
                }

                Console.WriteLine("Выберите размер:");
                Console.WriteLine("1. Маленькая");
                Console.WriteLine("2. Средняя");
                Console.WriteLine("3. Большая");
                Console.Write("Ваш выбор: ");

                if (int.TryParse(Console.ReadLine(), out var sizeChoice) && sizeChoice >= 1 && sizeChoice <= 3)
                {
                    pizza.Size = (PizzaSize)(sizeChoice - 1);
                }

                _pizzas.Add(pizza);
                Console.WriteLine($"Пицца \"{pizza.Name}\" добавлена. Цена: {pizza.Price} руб.");
                Console.ReadKey();
            }
            else if (choice == "2")
            {
                Console.Clear();
                Console.WriteLine("Создание комбинированной пиццы");
                Console.WriteLine("==============================");

                var firstHalf = SelectItem("первую половину", _pizzas);
                var secondHalf = SelectItem("вторую половину", _pizzas);

                Console.Write("Введите размер (Small, Medium, Large): ");
                if (!Enum.TryParse(Console.ReadLine(), true, out PizzaSize size))
                {
                    Console.WriteLine("Неверный размер, используется Medium");
                    size = PizzaSize.Medium;
                }

                var combinedPizza = new CombinedPizza(firstHalf, secondHalf) { Size = size };
                _pizzas.Add(combinedPizza);
                Console.WriteLine($"Комбинированная пицца \"{combinedPizza.Name}\" добавлена. Цена: {combinedPizza.Price} руб.");
                Console.ReadKey();
            }
        }

        private void EditPizza()
        {
            Console.Clear();
            Console.WriteLine("     Редактировать пиццу     ");
            Console.WriteLine("=============================");

            var pizza = SelectItem("пиццу для редактирования", _pizzas);
            if (pizza == null) return;

            Console.WriteLine("1. Переименовать");
            Console.WriteLine("2. Изменить основу");
            Console.WriteLine("3. Добавить ингредиент");
            Console.WriteLine("4. Удалить ингредиент");
            Console.WriteLine("5. Изменить бортик");
            Console.WriteLine("6. Изменить размер");

            Console.Write("Выберите: ");
            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Новое название: ");
                    pizza.Name = Console.ReadLine();
                    break;
                case "2":
                    var dough = SelectItem("новую основу", _doughs);
                    if (dough != null) pizza.Dough = dough;
                    break;
                case "3":
                    var ingredient = SelectItem("ингредиент для добавления", _ingredients);
                    if (ingredient != null)
                    {
                        Console.Write("Удвоить ингредиент? (y/n): ");
                        var doubleIng = Console.ReadLine()?.ToLower() == "y";
                        pizza.AddIngredient(ingredient, doubleIng);
                    }
                    break;
                case "4":
                    var toRemove = SelectItem("ингредиент для удаления", pizza.Ingredients.Distinct().ToList());
                    if (toRemove != null) pizza.RemoveIngredient(toRemove);
                    break;
                case "5":
                    Console.Write("Удалить текущий бортик? (y/n): ");
                    if (Console.ReadLine()?.ToLower() == "y")
                    {
                        pizza.Border = null;
                    }
                    else
                    {
                        var border = SelectItem("новый бортик", _borders);
                        if (border != null)
                        {
                            try
                            {
                                pizza.SetBorder(border);
                            }
                            catch (ArgumentException ex)
                            {
                                Console.WriteLine($"Ошибка: {ex.Message}");
                            }
                        }
                    }
                    break;
                case "6":
                    Console.Write("Введите размер (Small, Medium, Large): ");
                    if (Enum.TryParse(Console.ReadLine(), true, out PizzaSize size))
                    {
                        pizza.Size = size;
                    }
                    else
                    {
                        Console.WriteLine("Неверный размер!");
                    }
                    break;
                default:
                    Console.WriteLine("Неверный выбор!");
                    break;
            }

            Console.WriteLine("Изменения сохранены");
            Console.ReadKey();
        }

        private void DeletePizza()
        {
            Console.Clear();
            Console.WriteLine("        Удалить пиццу        ");
            Console.WriteLine("=============================");

            var pizza = SelectItem("пиццу для удаления", _pizzas);
            if (pizza != null)
            {
                _pizzas.Remove(pizza);
                Console.WriteLine("Пицца удалена");
                Console.ReadKey();
            }
        }

        private void FilterPizzas()
        {
            Console.Clear();
            Console.WriteLine("      Фильтровать пиццы      ");
            Console.WriteLine("=============================");

            Console.WriteLine("1. По названию");
            Console.WriteLine("2. По ингредиенту");
            Console.WriteLine("3. По основе");
            Console.WriteLine("4. По цене (максимальной)");
            Console.WriteLine("5. По наличию бортика");
            Console.Write("Выберите критерий: ");

            IEnumerable<Pizza> filtered = _pizzas;

            Console.Write("Выберите: ");
            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Введите часть названия: ");
                    var namePart = Console.ReadLine();
                    filtered = filtered.Where(p => p.Name.Contains(namePart, StringComparison.OrdinalIgnoreCase));
                    break;
                case "2":
                    var ingredient = SelectItem("ингредиент", _ingredients);
                    if (ingredient != null)
                        filtered = filtered.Where(p => p.Ingredients.Any(i => i.Equals(ingredient)));
                    break;
                case "3":
                    var dough = SelectItem("основу", _doughs);
                    if (dough != null)
                        filtered = filtered.Where(p => p.Dough.Equals(dough));
                    break;
                case "4":
                    Console.Write("Введите максимальную цену: ");
                    if (decimal.TryParse(Console.ReadLine(), out var maxPrice))
                        filtered = filtered.Where(p => p.Price <= maxPrice);
                    break;
                case "5":
                    Console.Write("С бортиком? (y/n): ");
                    var hasBorder = Console.ReadLine()?.ToLower() == "y";
                    filtered = hasBorder ? filtered.Where(p => p.Border != null) : filtered.Where(p => p.Border == null);
                    break;
                default:
                    Console.WriteLine("Неверный выбор");
                    Console.ReadKey();
                    return;
            }

            DisplayItems(filtered.ToList(), "отфильтрованных пицц");
        }

        public Pizza CreateCustomPizza()
        {
            Console.Clear();
            Console.WriteLine("      Создать новую пиццу     ");
            Console.WriteLine("==============================");

            Console.Write("Введите название пиццы: ");
            var name = Console.ReadLine();

            var dough = SelectItem("основу", _doughs);
            if (dough == null) return null;

            var pizza = new Pizza(name, dough);

            Console.WriteLine("Добавьте ингредиенты:");
            while (true)
            {
                var ingredient = SelectItem("ингредиент", _ingredients);
                if (ingredient == null) break;

                Console.Write("Удвоить ингредиент? (y/n): ");
                var doubleIng = Console.ReadLine()?.ToLower() == "y";

                pizza.AddIngredient(ingredient, doubleIng);
            }

            Console.Write("Добавить бортик? (y/n): ");
            if (Console.ReadLine() == "y")
            {
                var border = SelectItem("бортик", _borders);
                if (border != null)
                {
                    try
                    {
                        pizza.SetBorder(border);
                    }
                    catch (ArgumentException ex)
                    {
                        Console.WriteLine($"Ошибка: {ex.Message}");
                    }
                }
            }

            Console.Write("Введите размер (Small, Medium, Large): ");
            if (Enum.TryParse(Console.ReadLine(), true, out PizzaSize size))
            {
                pizza.Size = size;
            }
            else
            {
                Console.WriteLine("Неверный размер, используется Medium");
            }

            return pizza;
        }

        public Pizza CreateCombinedPizza()
        {
            Console.Clear();
            Console.WriteLine("Добавить комбинированную пиццу");
            Console.WriteLine("==============================");

            var firstHalf = SelectItem("первую половину", _pizzas);
            if (firstHalf == null) return null;

            var firstHalfBorders = _borders
                .Where(b => b.CompatiblePizzas.Count == 0 || b.CompatiblePizzas.Contains(firstHalf))
                .ToList();

            Console.WriteLine("\nДоступные бортики для первой половины:");
            DisplayItems(firstHalfBorders, "бортиков");

            var firstCrust = SelectItem("бортик для первой половины", firstHalfBorders);

            var secondHalf = SelectItem("вторую половину", _pizzas);
            if (secondHalf == null) return null;

            var secondHalfBorders = _borders
                .Where(b => b.CompatiblePizzas.Count == 0 || b.CompatiblePizzas.Contains(secondHalf))
                .ToList();

            Console.WriteLine("\nДоступные бортики для второй половины:");
            DisplayItems(secondHalfBorders, "бортиков");

            var secondCrust = SelectItem("бортик для второй половины", secondHalfBorders);

            Console.Write("Введите размер (Small, Medium, Large): ");
            if (!Enum.TryParse(Console.ReadLine(), true, out PizzaSize size))
            {
                Console.WriteLine("Неверный размер, используется Medium");
                size = PizzaSize.Medium;
            }

            return new CombinedPizza(firstHalf, secondHalf) { Size = size };
        }
    }
}
