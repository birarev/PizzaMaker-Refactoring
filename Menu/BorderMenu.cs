using PizzaMaker.Models;

namespace PizzaMaker.Menu
{
    public class BorderMenu : DataMenu
    {
        public void BordersMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("           Бортики           ");
                Console.WriteLine("=============================");
                Console.WriteLine("1. Список бортиков");
                Console.WriteLine("2. Добавить бортик");
                Console.WriteLine("3. Редактировать бортик");
                Console.WriteLine("4. Удалить бортик");
                Console.WriteLine("5. Настроить совместимость");
                Console.WriteLine("6. Назад");

                Console.Write("Выберите: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        DisplayItems(_borders, "бортиков");
                        break;
                    case "2":
                        AddBorder();
                        break;
                    case "3":
                        EditBorder();
                        break;
                    case "4":
                        DeleteBorder();
                        break;
                    case "5":
                        ConfigureCompatibility();
                        break;
                    case "6":
                        return;
                    default:
                        Console.WriteLine("Неверный выбор!");
                        break;
                }
            }
        }

        private void AddBorder()
        {
            Console.Clear();
            Console.WriteLine("       Добавить бортик       ");
            Console.WriteLine("=============================");

            Console.Write("Введите название бортика: ");
            var name = Console.ReadLine();

            Console.Write("Введите стоимость: ");
            if (!decimal.TryParse(Console.ReadLine(), out var price))
            {
                Console.WriteLine("Некорректная стоимость");
                Console.ReadKey();
                return;
            }

            _borders.Add(new Border(name, price));
            Console.WriteLine("Бортик добавлен");
            Console.ReadKey();
        }

        private void EditBorder()
        {
            Console.Clear();
            Console.WriteLine("     Редактировать бортик    ");
            Console.WriteLine("=============================");

            var border = SelectItem("бортик для редактирования", _borders);
            if (border == null) return;

            Console.Write("Новое название: ");
            border.Name = Console.ReadLine();

            Console.Write("Новая стоимость: ");
            if (decimal.TryParse(Console.ReadLine(), out var price))
            {
                border.Price = price;
                Console.WriteLine("Изменения сохранены");
            }
            else
            {
                Console.WriteLine("Некорректная стоимость");
            }
            Console.ReadKey();
        }

        private void DeleteBorder()
        {
            Console.Clear();
            Console.WriteLine("        Удалить бортик       ");
            Console.WriteLine("=============================");

            var border = SelectItem("бортик для удаления", _borders);
            if (border != null)
            {
                _borders.Remove(border);
                Console.WriteLine("Бортик удален");
                Console.ReadKey();
            }
        }

        private void ConfigureCompatibility()
        {
            Console.Clear();
            Console.WriteLine("   Настроить совместимость   ");
            Console.WriteLine("=============================");

            var border = SelectItem("бортик для настройки", _borders);
            if (border == null) return;

            Console.WriteLine($"Текущая совместимость бортика '{border.Name}':");
            DisplayItems(border.CompatiblePizzas, "совместимых пицц");

            Console.WriteLine("1. Добавить совместимую пиццу");
            Console.WriteLine("2. Удалить совместимую пиццу");
            Console.WriteLine("3. Очистить список (совместим со всеми)");
            
            Console.Write("Выберите действие: ");
            var choice = Console.ReadLine();
            
            switch (choice)
            {
                case "1":
                    AddCompatiblePizza(border);
                    break;
                case "2":
                    RemoveCompatiblePizza(border);
                    break;
                case "3":
                    border.CompatiblePizzas.Clear();
                    Console.WriteLine("Список совместимости очищен");
                    break;
                default:
                    Console.WriteLine("Неверный выбор");
                    break;
            }
            Console.ReadKey();
        }

        private void AddCompatiblePizza(Border border)
        {
            Console.Clear();
            Console.WriteLine("  Добавить совместимую пиццу ");
            Console.WriteLine("=============================");

            var pizza = SelectItem("пиццу для добавления", _pizzas);
            if (pizza != null && !border.CompatiblePizzas.Contains(pizza))
            {
                border.CompatiblePizzas.Add(pizza);
                Console.WriteLine("Пицца добавлена в список совместимых");
            }
        }

        private void RemoveCompatiblePizza(Border border)
        {
            Console.Clear();
            Console.WriteLine("  Удалить совместимую пиццу  ");
            Console.WriteLine("=============================");

            var pizza = SelectItem("пиццу для удаления", border.CompatiblePizzas);
            if (pizza != null)
            {
                border.CompatiblePizzas.Remove(pizza);
                Console.WriteLine("Пицца удалена из списка совместимых");
            }
        }
    }
}
