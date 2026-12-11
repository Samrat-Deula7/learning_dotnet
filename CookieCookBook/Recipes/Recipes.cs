using CookieCookBook.Recipes.Ingredients;

namespace CookieCookBook.Recipes
{


    // This is simply an wrapper for an collection of ingredients.
    public class Recipe
    {
        public List<Ingredient> Ingredients { get; }

        public Recipe(List<Ingredient> ingredients)
        {
            Ingredients = ingredients;
        }

        public override string ToString()
        {
            var steps = new List<string>();
            foreach (var ingredient in Ingredients)
            {
                steps.Add($"{ingredient.Name}. {ingredient.PreparationInstructions}");
            }
            return string.Join(Environment.NewLine, steps);
        }
    }
}