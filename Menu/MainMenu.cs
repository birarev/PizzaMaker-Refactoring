using System;

namespace PizzaMaker.Menu
{
    public class MainMenu
    {
        private readonly PizzaMenu _pizzaService;
        private readonly IngredientMenu _ingredientService;
        private readonly DoughMenu _doughService;
        private readonly BorderMenu _borderService;
        private readonly OrderMenu _orderService;

        public MainMenu(
            PizzaMenu pizzaService,
            IngredientMenu ingredientService,
            DoughMenu doughService,
            BorderMenu borderService,
            OrderMenu orderService)
        {
            _pizzaService = pizzaService;
            _ingredientService = ingredientService;
            _doughService = doughService;
            _borderService = borderService;
            _orderService = orderService;
        }

        public void ShowMainMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("      Конструктор пиццы");
                Console.WriteLine("=============================");
                Console.WriteLine("1. Пиццы");
                Console.WriteLine("2. Ингредиенты");
                Console.WriteLine("3. Основы");
                Console.WriteLine("4. Бортики");
                Console.WriteLine("5. Заказы");
                Console.WriteLine("6. Выход");

                Console.Write("Выберите: ");
                var choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        _pizzaService.PizzasMenu();
                        break;
                    case "2":
                        _ingredientService.IngredientsMenu();
                        break;
                    case "3":
                        _doughService.DoughsMenu();
                        break;
                    case "4":
                        _borderService.BordersMenu();
                        break;
                    case "5":
                        _orderService.OrdersMenu();
                        break;
                    case "6":
                        return;
                    default:
                        Console.WriteLine("Неверный выбор!");
                        break;
                }
            }
        }
    }
}