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
}
}