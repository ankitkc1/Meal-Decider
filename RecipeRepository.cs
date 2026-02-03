namespace MealDecider;


//interface for recipe repository
public interface IRecipeRepository
{
    IEnumerable<Recipe> GetAllRecipes();
    void AddRecipe(Recipe recipe);
}

public class RecipeRepository : IRecipeRepository
{
    private List<Recipe> _recipes = new();


    //add recipe method to add to internal list
    public void AddRecipe(Recipe recipe) => _recipes.Add(recipe);


    //return all recipe as IEnumerable
    public IEnumerable<Recipe> GetAllRecipes() => _recipes;
}
