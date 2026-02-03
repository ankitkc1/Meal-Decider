using Microsoft.Data.Sqlite;

namespace MealDecider;

public static class Database
{
    //DB file path
    private static readonly string _dbPath =
        Path.Combine(AppContext.BaseDirectory, "mealdecider.db");

    public static string ConnectionString => $"Data Source={_dbPath};Cache=Shared";
    //create  a sql table if not exist
    public static void EnsureCreated()
    {
        using var con = new SqliteConnection(ConnectionString);
        con.Open();

        using var cmd = con.CreateCommand();
        cmd.CommandText = @"
        PRAGMA foreign_keys = ON;

        CREATE TABLE IF NOT EXISTS Ingredients (
            Id   INTEGER PRIMARY KEY AUTOINCREMENT,
            Name TEXT NOT NULL UNIQUE
        );

        CREATE TABLE IF NOT EXISTS Recipes (
            Id   INTEGER PRIMARY KEY AUTOINCREMENT,
            Name TEXT NOT NULL UNIQUE
        );

        CREATE TABLE IF NOT EXISTS RecipeIngredients (
            RecipeId     INTEGER NOT NULL,
            IngredientId INTEGER NOT NULL,
            PRIMARY KEY (RecipeId, IngredientId),
            FOREIGN KEY (RecipeId) REFERENCES Recipes(Id) ON DELETE CASCADE,
            FOREIGN KEY (IngredientId) REFERENCES Ingredients(Id) ON DELETE CASCADE
        );

        CREATE TABLE IF NOT EXISTS SelectedIngredients (
            IngredientId INTEGER PRIMARY KEY,
            FOREIGN KEY (IngredientId) REFERENCES Ingredients(Id) ON DELETE CASCADE
        );
        ";
        cmd.ExecuteNonQuery();
    }
}
