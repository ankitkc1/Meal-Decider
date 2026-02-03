namespace MealDecider;

public interface IIngredientRepository
{
    List<Ingredient> GetAll();
    Ingredient? FindByName(string name);
    Ingredient Upsert(string name);
}
