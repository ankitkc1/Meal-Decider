namespace MealDecider;
//interface for selected data
public interface ISelectionRepository
{
    HashSet<int> LoadSelectedIngredientIds();
    void SetSelected(int ingredientId, bool isSelected);
    void ClearAll();
}
