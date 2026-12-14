using PizzaMaker.Enums;
using PizzaMaker.Models;
using System.Globalization;

namespace PizzaMaker.Menu
{
    public class OrderMenu : DataMenu
    {
        private readonly PizzaMenu _pizzaService;

        public OrderMenu(PizzaMenu pizzaService)
        {
            _pizzaService = pizzaService;
        }

        public void OrdersMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("            Заказы           ");
                Console.WriteLine("=============================");
                Console.WriteLine("1. Список заказов");
                Console.WriteLine("2. Создать заказ");
                Console.WriteLine("3. Удалить заказ");
                Console.WriteLine("4. Фильтровать заказы");
                Console.WriteLine("5. Назад");
                Console.Write("Выберите: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        ListOrders();
                        break;
                    case "2":
                        CreateOrder();
                        break;
                    case "3":
                        DeleteOrder();
                        break;
                    case "4":
                        FilterOrders();
                        break;
                    case "5":
                        return;
                    default:
                        Console.WriteLine("Неверный выбор!");
                        break;
                }
            }
        }

        private void ListOrders()
        {
            Console.Clear();
            Console.WriteLine("        Список заказов       ");
            Console.WriteLine("=============================");

            if (!_orders.Any())
            {
                Console.WriteLine("Заказы не найдены");
            }
            else
            {
                foreach (var order in _orders)
                {
                    Console.WriteLine(order);
                }
            }

            Console.ReadKey();
        }

        public void CreateOrder()
        {

            Console.Clear(); 
            Console.WriteLine("        Создать заказ        ");
            Console.WriteLine("=============================");

            var order = new Order();

            Console.WriteLine("Добавьте пиццы в заказ:");
            while (true)
            {
                Console.Clear();
                Console.WriteLine("1. Добавить готовую пиццу");
                Console.WriteLine("2. Создать новую пиццу");
                Console.WriteLine("3. Добавить комбинированную пиццу");
                Console.WriteLine("4. Завершить заказ");
                Console.Write("Выберите опцию: ");

                var choice = Console.ReadLine();
                Pizza pizza = null;

                switch (choice)
                {
                    case "1":
                        pizza = SelectReadyPizza();
                        break;
                    case "2":
                        pizza = _pizzaService.CreateCustomPizza();
                        break;
                    case "3":
                        pizza = _pizzaService.CreateCombinedPizza();
                        break;
                    case "4":
                        if (FinalizeOrder(order))
                            return;
                        break;
                    default:
                        Console.WriteLine("Неверный выбор!");
                        break;
                }

                if (pizza != null)
                {
                    order.AddPizza(pizza);
                    Console.WriteLine($"Пицца '{pizza.Name}' добавлена в заказ");
                }
            }
        }

        private Pizza SelectReadyPizza()
        {
            Console.Clear();
            Console.WriteLine("    Добавить готовую пиццу   ");
            Console.WriteLine("=============================");

            var pizza = SelectItem("готовую пиццу", _pizzas);
            if (pizza != null)
            {
                Console.Write("Введите размер (Small, Medium, Large): ");
                if (Enum.TryParse(Console.ReadLine(), true, out PizzaSize size))
                {
                    var clone = pizza.Clone();
                    clone.Size = size;
                    return clone;
                }
                Console.WriteLine("Неверный размер, используется Medium");
            }
            return pizza;
        }

        private bool FinalizeOrder(Order order)
        {
            if (order.Pizzas.Count == 0)
            {
                Console.WriteLine("Заказ не создан: нет пицц в заказе");
                Console.ReadKey();
                return true;
            }

            Console.Write("Комментарий к заказу: ");
            order.Comment = Console.ReadLine();

            SetOrderTime(order);

            _orders.Add(order);
            Console.WriteLine("Заказ успешно создан!");
            Console.ReadKey();
            return true;
        }

        private void SetOrderTime(Order order)
        {
            Console.Write("Установить отложенное время заказа? (y/n): ");
            if (Console.ReadLine() == "y")
            {
                Console.Write("Введите дату и время: ");
                if (DateTime.TryParse(Console.ReadLine(), out var orderTime))
                {
                    order.OrderTime = orderTime;
                    return;
                }
                Console.WriteLine("Некорректная дата, используется текущее время");
            }
        }

        private void DeleteOrder()
        {
            Console.Clear();
            Console.WriteLine("        Удалить заказ        ");
            Console.WriteLine("=============================");

            var order = SelectItem("заказ для удаления", _orders);
            if (order != null)
            {
                _orders.Remove(order);
                Console.WriteLine("Заказ удален");
                Console.ReadKey();
            }
        }

        private void FilterOrders()
        {
            Console.Clear();
            Console.WriteLine("      Фильтровать заказы     ");
            Console.WriteLine("=============================");

            Console.WriteLine("Фильтрация заказов:");
            Console.WriteLine("1. По цене (минимальной)");
            Console.WriteLine("2. По количеству пицц");
            
            Console.Write("Выберите критерий: ");
            var choice = Console.ReadLine();

            IEnumerable<Order> filtered = _orders;

            switch (choice)
            {
                case "1":
                    Console.Write("Введите минимальную цену: ");
                    if (decimal.TryParse(Console.ReadLine(), out var minPrice))
                        filtered = filtered.Where(o => o.TotalPrice >= minPrice);
                    break;
                case "2":
                    Console.Write("Введите минимальное количество пицц: ");
                    if (int.TryParse(Console.ReadLine(), out var minCount))
                        filtered = filtered.Where(o => o.Pizzas.Count >= minCount);
                    break;
                default:
                    Console.WriteLine("Неверный выбор!");
                    break;
            }

            DisplayItems(filtered.ToList(), "отфильтрованных заказов");
        }
    }
}
