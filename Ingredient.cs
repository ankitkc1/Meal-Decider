namespace MealDecider;

public class Ingredient : IEquatable<Ingredient>
{
    //id for ingredient to identify in db
    public int Id { get; }
    public string Name { get; }

    public Ingredient(string name) : this(0, name) { }
    //constructor
    public Ingredient(int id,string name)
    {
        //validate and normalize name
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Ingredient name cannot be empty.");
        Id = id;
        Name = Normalize(name);
    }

    //method to make ingredient names consistent by removing extra spaces && convert all to lowercase
    private static string Normalize(string s)
    {
        string trimmed = s.Trim();
        string lower = trimmed.ToLowerInvariant();
        return lower;
    }

    //convert first letter to uppercase for display
    public string DisplayName => char.ToUpper(Name[0]) + Name.Substring(1);

    //compares two ingredient objects by comparing their name
    public bool Equals(Ingredient? other)
    {
        if (other == null)
        {
            return false;
        }

        if (this.Name == other.Name)
        {
            return true;
        }

        return false;
    }

    //makes sure Ingredient can be compared even when treated as an object
    public override bool Equals(object? obj)
    {
        Ingredient? other = obj as Ingredient;
        return Equals(other);
    }
    //returned hash code  used by HashSet for lookup
    public override int GetHashCode()
    {
        int code = Name.GetHashCode();
        return code;
    }
}

