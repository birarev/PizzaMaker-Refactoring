using PizzaMaker.Menu;

namespace PizzaMaker
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var ingredientService = new IngredientMenu();
            var doughService = new DoughMenu();
            var borderService = new BorderMenu();
            var pizzaService = new PizzaMenu();
            var orderService = new OrderMenu(pizzaService);

            var mainMenu = new MainMenu(
                pizzaService,
                ingredientService,
                doughService,
                borderService,
                orderService);

            mainMenu.ShowMainMenu();
        }
    }
}