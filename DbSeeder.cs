using Microsoft.Data.Sqlite;

namespace MealDecider;

public static class DbSeeder
{
    public static void SeedIfEmpty(string connectionString)
    {
        using var con = new SqliteConnection(connectionString);
        con.Open();

        //if recipes exist,it assume db is seeded
        using (var check = con.CreateCommand())
        {
            check.CommandText = "SELECT COUNT(*) FROM Recipes;";
            long count = (long)check.ExecuteScalar()!;
            if (count > 0) return;
        }

        var repo = new SqliteRecipeRepository(connectionString);

        //create ingredients list
        var ingredients = new List<Ingredient>
        {
            new("tomato"), new("onion"), new("garlic"), new("paneer"), new("rice"),
            new("pasta"), new("cheese"), new("egg"), new("milk"), new("butter"),
            new("spinach"), new("potato"), new("carrot"), new("beans"), new("nutella"),
        };

        //add recipes
        var soup = new Recipe("Tomato Soup");
        soup.AddIngredient(new Ingredient("tomato"));
        soup.AddIngredient(new Ingredient("onion"));
        soup.AddIngredient(new Ingredient("garlic"));
        repo.AddRecipe(soup);

        var pasta = new Recipe("Veg Pasta");
        pasta.AddIngredient(new Ingredient("paneer"));
        pasta.AddIngredient(new Ingredient("pasta"));
        pasta.AddIngredient(new Ingredient("garlic"));
        pasta.AddIngredient(new Ingredient("cheese"));
        repo.AddRecipe(pasta);

        var omelette = new Recipe("Cheese Omelette");
        omelette.AddIngredient(new Ingredient("egg"));
        omelette.AddIngredient(new Ingredient("cheese"));
        omelette.AddIngredient(new Ingredient("butter"));
        repo.AddRecipe(omelette);

        var fry = new Recipe("Veg Fry");
        fry.AddIngredient(new Ingredient("carrot"));
        fry.AddIngredient(new Ingredient("nutella"));
        fry.AddIngredient(new Ingredient("spinach"));
        fry.AddIngredient(new Ingredient("beans"));
        repo.AddRecipe(fry);

        var friedRice = new Recipe("Fried Rice");
        friedRice.AddIngredient(new Ingredient("rice"));
        friedRice.AddIngredient(new Ingredient("carrot"));
        friedRice.AddIngredient(new Ingredient("beans"));
        friedRice.AddIngredient(new Ingredient("onion"));
        friedRice.AddIngredient(new Ingredient("egg"));
        repo.AddRecipe(friedRice);

        var ricepudding = new Recipe("Rice Pudding");
        ricepudding.AddIngredient(new Ingredient("rice"));
        ricepudding.AddIngredient(new Ingredient("milk"));
        repo.AddRecipe(ricepudding);
    }
}
