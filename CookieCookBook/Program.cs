
using System.Text.Json;
using CookieCookBook.App;
using CookieCookBook.DataAccess;
using CookieCookBook.FileAccess;
using CookieCookBook.Recipes;
using CookieCookBook.Recipes.Ingredients;

try
{

    const FileFormat Format = FileFormat.Json;

    IStringsRepository stringsRepository = Format == FileFormat.Json ?
        new StringJsonRepository() :
        new StringTextualRepository();

    const string FileName = "recipes";
    var FileMetadata = new FileMetadata(FileName, Format);

    var ingredientsRegister = new IngredientsRegister();

    var cookiesRecipesApp = new CookieRecipesApp(
        new RecipesRepository(stringsRepository, ingredientsRegister),
        new RecipesConsoleUserInteraction(ingredientsRegister));

    cookiesRecipesApp.Run(FileMetadata.ToPath());

}
catch (Exception ex)
{
    Console.WriteLine("Sorry! The application experienced" +
    "an unexpected error and will have to be closed. " +
    "Ther error message: " + ex.Message);
}

