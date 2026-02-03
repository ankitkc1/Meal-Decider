namespace MealDecider;
public class MatchInfo
{
    //hold result of recipe that was matchd
    public Recipe Recipe { get; }
    //store matching percentage
    public double MatchPercentage { get; }
    //list of ingredient matched
    public IReadOnlyList<Ingredient> MatchedIngredients { get; }
    //list of ingrident that are missing
    public IReadOnlyList<Ingredient> MissingIngredients { get; }
    //if no mising ingredient then ready to ccok
    public bool ReadyToCook => MissingIngredients.Count == 0;
    //constructor
    public MatchInfo(Recipe recipe, double matchPercentage, IReadOnlyList<Ingredient> missingIngredients, IReadOnlyList<Ingredient> matchedIngredients) {
        Recipe = recipe;
        MatchPercentage = matchPercentage;
        MissingIngredients = missingIngredients;
        MatchedIngredients = matchedIngredients;
    }
}
