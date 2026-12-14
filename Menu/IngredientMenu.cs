using PizzaMaker.Models;

namespace PizzaMaker.Menu
{
    public class IngredientMenu : DataMenu
    {
        public void IngredientsMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("         Ингредиенты         ");
                Console.WriteLine("=============================");
                Console.WriteLine("1. Список ингредиентов");
                Console.WriteLine("2. Добавить ингредиент");
                Console.WriteLine("3. Редактировать ингредиент");
                Console.WriteLine("4. Удалить ингредиент");
                Console.WriteLine("5. Назад");

                Console.Write("Выберите: ");
                var choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        DisplayItems(_ingredients, "ингредиентов");
                        break;
                    case "2":
                        AddIngredient();
                        break;
                    case "3":
                        EditIngredient();
                        break;
                    case "4":
                        DeleteIngredient();
                        break;
                    case "5":
                        return;
                    default:
                        Console.WriteLine("Неверный выбор!");
                        break;
                }
            }
        }

        private void AddIngredient()
        {
            Console.Clear();
            Console.WriteLine("     Добавить ингредиент     ");
            Console.WriteLine("=============================");

            Console.Write("Введите название ингредиента: ");
            var name = Console.ReadLine();

            Console.Write("Введите стоимость: ");
            if (!decimal.TryParse(Console.ReadLine(), out var price))
            {
                Console.WriteLine("Некорректная стоимость");
                return;
            }

            _ingredients.Add(new Ingredient(name, price));
            Console.WriteLine("Ингредиент добавлен");
        }

        private void EditIngredient()
        {
            Console.Clear();
            Console.WriteLine("   Редактировать ингредиент  ");
            Console.WriteLine("=============================");

            var ingredient = SelectItem("Ингредиент для редактирования", _ingredients);
            if (ingredient == null) return;

            Console.Write("Новое название: ");
            ingredient.Name = Console.ReadLine();

            Console.Write("Новая стоимость: ");
            if (decimal.TryParse(Console.ReadLine(), out var price))
            {
                ingredient.Price = price;
                Console.WriteLine("Изменения сохранены");
            }
            else
            {
                Console.WriteLine("Некорректная стоимость");
            }
        }

        private void DeleteIngredient()
        {
            Console.Clear();
            Console.WriteLine("      Удалить ингредиент     ");
            Console.WriteLine("=============================");

            var ingredient = SelectItem("Ингредиент для удаления", _ingredients);
            if (ingredient != null)
            {
                _ingredients.Remove(ingredient);
                Console.WriteLine("Ингредиент удален");
                Console.ReadKey();
            }
        }
    }
}
