using SplashKitSDK;

namespace MealDecider;

public static class Program
{
    public static void Main()
    {
        //ensure db is created
        Database.EnsureCreated();

        //Seed only once
        DbSeeder.SeedIfEmpty(Database.ConnectionString);

        //Use SQLite repos
        IRecipeRepository recipeRepo = new SqliteRecipeRepository(Database.ConnectionString);
        IIngredientRepository ingredientRepo = new SqliteIngredientRepository(Database.ConnectionString);
        ISelectionRepository selectionRepo = new SqliteSelectionRepository(Database.ConnectionString);


        var ingredients = ingredientRepo.GetAll();

        IMealDeciderService service = new MealDeciderService(recipeRepo);
        var ui = new MealDeciderUI(ingredients, service, selectionRepo);

        new Window("Meal Decider", 1200, 800);

        while (!SplashKit.WindowCloseRequested("Meal Decider"))
        {
            SplashKit.ProcessEvents();
            SplashKit.ClearScreen(Color.RGBColor(250, 250, 250));

            ui.HandleInput();
            ui.Draw();

            SplashKit.RefreshScreen(60);
        }
    }
}
