using Microsoft.Data.Sqlite;

namespace MealDecider;

public class SqliteRecipeRepository : IRecipeRepository
{
    private readonly string _cs;

    public SqliteRecipeRepository(string connectionString)
    {
        _cs = connectionString;
    }

    public void AddRecipe(Recipe recipe)
    {
        using var con = new SqliteConnection(_cs);
        con.Open();

        using var tx = con.BeginTransaction();

        //Insert recipe, then get Id
        int recipeId;
        using (var insR = con.CreateCommand())
        {
            insR.Transaction = tx;
            insR.CommandText = "INSERT OR IGNORE INTO Recipes(Name) VALUES(@name);";
            insR.Parameters.AddWithValue("@name", recipe.Name);
            insR.ExecuteNonQuery();
        }

        using (var getR = con.CreateCommand())
        {
            getR.Transaction = tx;
            getR.CommandText = "SELECT Id FROM Recipes WHERE Name=@name;";
            getR.Parameters.AddWithValue("@name", recipe.Name);
            recipeId = Convert.ToInt32(getR.ExecuteScalar());
        }

        //Upsert each ingredient and link it
        foreach (var ing in recipe.Ingredients)
        {
            int ingId;

            using (var insI = con.CreateCommand())
            {
                insI.Transaction = tx;
                insI.CommandText = "INSERT OR IGNORE INTO Ingredients(Name) VALUES(@name);";
                insI.Parameters.AddWithValue("@name", ing.Name);
                insI.ExecuteNonQuery();
            }

            using (var getI = con.CreateCommand())
            {
                getI.Transaction = tx;
                getI.CommandText = "SELECT Id FROM Ingredients WHERE Name=@name;";
                getI.Parameters.AddWithValue("@name", ing.Name);
                ingId = Convert.ToInt32(getI.ExecuteScalar());
            }

            using (var link = con.CreateCommand())
            {
                link.Transaction = tx;
                link.CommandText = @"
                INSERT OR IGNORE INTO RecipeIngredients(RecipeId, IngredientId)
                VALUES(@rid, @iid);";
                link.Parameters.AddWithValue("@rid", recipeId);
                link.Parameters.AddWithValue("@iid", ingId);
                link.ExecuteNonQuery();
            }
        }

        tx.Commit();
    }

    public IEnumerable<Recipe> GetAllRecipes()
    {
        using var con = new SqliteConnection(_cs);
        con.Open();

        using var cmd = con.CreateCommand();
        cmd.CommandText = @"
        SELECT
            r.Id,
            r.Name,
            i.Id,
            i.Name
        FROM Recipes r
        LEFT JOIN RecipeIngredients ri ON ri.RecipeId = r.Id
        LEFT JOIN Ingredients i ON i.Id = ri.IngredientId
        ORDER BY r.Name, i.Name;";

        using var reader = cmd.ExecuteReader();

        var recipes = new Dictionary<int, Recipe>();

        while (reader.Read())
        {
            int recipeId = reader.GetInt32(0);
            string recipeName = reader.GetString(1);

            if (!recipes.TryGetValue(recipeId, out var recipe))
            {
                recipe = new Recipe(recipeId, recipeName);
                recipes[recipeId] = recipe;
            }

            // ingredient columns can be NULL if recipe has no ingredients
            if (!reader.IsDBNull(2))
            {
                int ingId = reader.GetInt32(2);
                string ingName = reader.GetString(3);
                recipe.AddIngredient(new Ingredient(ingId, ingName));
            }
        }

        return recipes.Values;
    }
}
