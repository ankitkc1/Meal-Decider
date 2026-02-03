using Microsoft.Data.Sqlite;

namespace MealDecider;

public class SqliteSelectionRepository : ISelectionRepository
{
    private readonly string _cs;

    public SqliteSelectionRepository(string connectionString)
    {
        _cs = connectionString;
    }

    public HashSet<int> LoadSelectedIngredientIds()
    {
        var selected = new HashSet<int>();

        using var con = new SqliteConnection(_cs);
        con.Open();

        using var cmd = con.CreateCommand();
        cmd.CommandText = "SELECT IngredientId FROM SelectedIngredients;";

        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            selected.Add(r.GetInt32(0));
        }

        return selected;
    }

    public void SetSelected(int ingredientId, bool isSelected)
    {
        using var con = new SqliteConnection(_cs);
        con.Open();

        using var cmd = con.CreateCommand();

        if (isSelected)
        {
            cmd.CommandText = "INSERT OR IGNORE INTO SelectedIngredients(IngredientId) VALUES(@id);";
            cmd.Parameters.AddWithValue("@id", ingredientId);
        }
        else
        {
            cmd.CommandText = "DELETE FROM SelectedIngredients WHERE IngredientId = @id;";
            cmd.Parameters.AddWithValue("@id", ingredientId);
        }

        cmd.ExecuteNonQuery();
    }

    public void ClearAll()
    {
        using var con = new SqliteConnection(_cs);
        con.Open();

        using var cmd = con.CreateCommand();
        cmd.CommandText = "DELETE FROM SelectedIngredients;";
        cmd.ExecuteNonQuery();
    }
}
