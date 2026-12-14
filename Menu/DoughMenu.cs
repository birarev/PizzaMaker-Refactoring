using PizzaMaker.Models;

namespace PizzaMaker.Menu
{
    public class DoughMenu : DataMenu
    {
        public void DoughsMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("            Основы           ");
                Console.WriteLine("=============================");
                Console.WriteLine("1. Список основ");
                Console.WriteLine("2. Добавить основу");
                Console.WriteLine("3. Редактировать основу");
                Console.WriteLine("4. Удалить основу");
                Console.WriteLine("5. Назад");
                
                Console.Write("Выберите: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        DisplayItems(_doughs, "основ для пиццы");
                        break;
                    case "2":
                        AddDough();
                        break;
                    case "3":
                        EditDough();
                        break;
                    case "4":
                        DeleteDough();
                        break;
                    case "5":
                        return;
                    default:
                        Console.WriteLine("Неверный выбор!");
                        break;
                }
            }
        }

        private void AddDough()
        {
            Console.Clear();
            Console.WriteLine("       Добавить основу       ");
            Console.WriteLine("=============================");

            Console.Write("Введите название основы: ");
            var name = Console.ReadLine();

            Console.Write("Введите стоимость: ");
            if (!decimal.TryParse(Console.ReadLine(), out var price))
            {
                Console.WriteLine("Некорректная стоимость.");
                Console.ReadKey();
                return;
            }

            try
            {
                _doughs.Add(new Dough(name, price));
                Console.WriteLine("Основа добавлена.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
            Console.ReadKey();
        }

        private void EditDough()
        {
            Console.Clear();
            Console.WriteLine("     Редактировать основу    ");
            Console.WriteLine("=============================");

            var dough = SelectItem("основу для редактирования", _doughs);
            if (dough == null) return;

            Console.Write("Новое название: ");
            dough.Name = Console.ReadLine();

            Console.Write("Новая стоимость: ");
            if (decimal.TryParse(Console.ReadLine(), out var price))
            {
                try
                {
                    dough.Price = price;
                    Console.WriteLine("Изменения сохранены.");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine("Некорректная стоимость.");
            }
            Console.ReadKey();
        }

        private void DeleteDough()
        {
            Console.Clear();
            Console.WriteLine("        Удалить основу       ");
            Console.WriteLine("=============================");

            var dough = SelectItem("основу для удаления", _doughs);
            if (dough != null)
            {
                _doughs.Remove(dough);
                Console.WriteLine("Основа удалена.");
                Console.ReadKey();
            }
        }
    }
}