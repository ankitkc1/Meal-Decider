using Microsoft.Data.Sqlite;

namespace MealDecider;

public class SqliteIngredientRepository : IIngredientRepository
{
    private readonly string _cs;

    public SqliteIngredientRepository(string connectionString)
    {
        _cs = connectionString;
    }

    public List<Ingredient> GetAll()
    {
        var list = new List<Ingredient>();

        using var con = new SqliteConnection(_cs);
        con.Open();

        using var cmd = con.CreateCommand();
        cmd.CommandText = "SELECT Id, Name FROM Ingredients ORDER BY Name;";
        using var r = cmd.ExecuteReader();

        while (r.Read())
        {
            int id = r.GetInt32(0);
            string name = r.GetString(1);
            list.Add(new Ingredient(id, name));
        }

        return list;
    }

    public Ingredient? FindByName(string name)
    {
        string norm = new Ingredient(name).Name;

        using var con = new SqliteConnection(_cs);
        con.Open();

        using var cmd = con.CreateCommand();
        cmd.CommandText = "SELECT Id, Name FROM Ingredients WHERE Name = @name LIMIT 1;";
        cmd.Parameters.AddWithValue("@name", norm);

        using var r = cmd.ExecuteReader();
        if (!r.Read()) return null;

        return new Ingredient(r.GetInt32(0), r.GetString(1));
    }

    public Ingredient Upsert(string name)
    {
        string norm = new Ingredient(name).Name;

        using var con = new SqliteConnection(_cs);
        con.Open();

        // Insert if missing
        using (var ins = con.CreateCommand())
        {
            ins.CommandText = "INSERT OR IGNORE INTO Ingredients(Name) VALUES (@name);";
            ins.Parameters.AddWithValue("@name", norm);
            ins.ExecuteNonQuery();
        }

        // Fetch id
        using (var get = con.CreateCommand())
        {
            get.CommandText = "SELECT Id, Name FROM Ingredients WHERE Name = @name;";
            get.Parameters.AddWithValue("@name", norm);

            using var r = get.ExecuteReader();
            r.Read();
            return new Ingredient(r.GetInt32(0), r.GetString(1));
        }
    }
}
