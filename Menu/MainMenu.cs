using System;

namespace PizzaMaker.Menu
{
    public class MainMenu
    {
        private readonly PizzaMenu _pizzaMenu;
        private readonly IngredientMenu _ingredientMenu;
        private readonly DoughMenu _doughMenu;
        private readonly BorderMenu _borderMenu;
        private readonly OrderMenu _orderMenu;

        public MainMenu(
            PizzaMenu pizzaMenu,
            IngredientMenu ingredientMenu,
            DoughMenu doughMenu,
            BorderMenu borderMenu,
            OrderMenu orderMenu)
        {
            _pizzaMenu = pizzaMenu;
            _ingredientMenu = ingredientMenu;
            _doughMenu = doughMenu;
            _borderMenu = borderMenu;
            _orderMenu = orderMenu;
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
                        _pizzaMenu.PizzasMenu();
                        break;
                    case "2":
                        _ingredientMenu.IngredientsMenu();
                        break;
                    case "3":
                        _doughMenu.DoughsMenu();
                        break;
                    case "4":
                        _borderMenu.BordersMenu();
                        break;
                    case "5":
                        _orderMenu.OrdersMenu();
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