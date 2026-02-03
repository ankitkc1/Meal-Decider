namespace MealDecider;


//interface and display best 3 matches
public interface IMealDeciderService
{
    List<MatchInfo> FindBestMatches(
        HashSet<Ingredient> selected, 
        int take = 3
    );
}


//implementation of interface
public class MealDeciderService : IMealDeciderService
{
    private IRecipeRepository _repo;

    //constructor
    public MealDeciderService(IRecipeRepository repo)
    {
        _repo = repo;
    }

    
    public List<MatchInfo> FindBestMatches(HashSet<Ingredient> selected, int take = 3)
    {
        //if nothing is selected then no matches
        if (selected.Count == 0)
        {
            return new List<MatchInfo>();
        }

        //build match list
        List<MatchInfo> matches = new List<MatchInfo>();
        //iterate through all recipes from repositoruy
        foreach (Recipe recipe in _repo.GetAllRecipes())
        {
            MatchInfo info = recipe.MatchAgainst(selected);
            matches.Add(info);
        }

        //Sort highest MatchPercentage first and iff equal fewer missing ingredients first
        matches.Sort(CompareMatches);

        //Take top 3 results
        List<MatchInfo> result = new List<MatchInfo>();

        int limit = take;
        if (limit > matches.Count)
        {
            limit = matches.Count;
        }

        for (int i = 0; i < limit; i++)
        {
            result.Add(matches[i]);
        }

        return result;
    }

    //comparison method for sorting
    private static int CompareMatches(MatchInfo a, MatchInfo b)
    {
        //sort by match percentage
        if (a.MatchPercentage > b.MatchPercentage) return -1;
        if (a.MatchPercentage < b.MatchPercentage) return 1;

        //if same percentage then sort by less missing ingredients
        int aMissing = a.MissingIngredients.Count;
        int bMissing = b.MissingIngredients.Count;

        if (aMissing < bMissing) return -1;
        if (aMissing > bMissing) return 1;

        return 0;
    }

}

