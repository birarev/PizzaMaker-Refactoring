using PizzaMaker.Menu;

namespace PizzaMaker
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var ingredientMenu = new IngredientMenu();
            var doughMenu = new DoughMenu();
            var borderMenu = new BorderMenu();
            var pizzaMenu = new PizzaMenu();
            var orderMenu = new OrderMenu(pizzaMenu);

            var mainMenu = new MainMenu(
                pizzaMenu,
                ingredientMenu,
                doughMenu,
                borderMenu,
                orderMenu);

            mainMenu.ShowMainMenu();
        }
    }
}