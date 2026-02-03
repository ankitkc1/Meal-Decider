namespace MealDecider;
public class Recipe
{
    //id for recipe 
    public int Id { get; }
    public string Name { get; }

    //hashset to prevent duplicate ingredient recipee
    private HashSet<Ingredient> _ingredients = new();
    public Recipe(string name) : this(0, name) { }
    public Recipe(int id,string name)
    {
        //validate and normalize... exception handling
        if (string.IsNullOrWhiteSpace(name)) 
            throw new ArgumentException("Recipe name cannot be empty.");
        Id = id;
        Name = name.Trim();
    }

    //can read, but cannot modify ingredients directly
    public IReadOnlyCollection<Ingredient> Ingredients => _ingredients;

    //add ingredient to recipee;; hashset
    public void AddIngredient(Ingredient ingredient)
    {
        _ingredients.Add(ingredient);
    }

    //recipe matching
    public MatchInfo MatchAgainst(HashSet<Ingredient> selected)
    {
        //if no ingredient in recipe, return 0% as matching make nosense
        if (_ingredients.Count == 0)
            return new MatchInfo(this, 0, new List<Ingredient>(), new List<Ingredient>());

        //store missing ingredients
        List<Ingredient> missing = new List<Ingredient>();
        List<Ingredient> matched = new List<Ingredient>();

        foreach (Ingredient ing in _ingredients)
        {
            //if ingrdient not in selected , it dds to missing
            if (selected.Contains(ing))
                matched.Add(ing);      //matched
            else
                missing.Add(ing);      //missing
        }
        //calulate percentage
        int commonCount = _ingredients.Count - missing.Count;
        double percentage = (double)commonCount / _ingredients.Count * 100;

        return new MatchInfo(this, percentage, missing,matched);
    }
}
