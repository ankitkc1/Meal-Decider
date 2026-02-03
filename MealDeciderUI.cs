using SplashKitSDK;

namespace MealDecider;

public class MealDeciderUI
{
    private List<IngredientButton> _buttons = new();
    private List<RecipeResultCard> _results = new();
    private ISelectionRepository _selectionRepo;

    private ResetButton _resetBtn;

    private IMealDeciderService _service;

    //layout constants
    private const int _cols = 5;
    private const float _startX = 50;
    private const float _startY = 100;
    private const float _buttonWidth = 160;
    private const float _buttonHeight = 40;
    private const float _hGap = 15;
    private const float _vGap = 12;

    //constructor
    public MealDeciderUI(List<Ingredient> ingredients, IMealDeciderService service,ISelectionRepository selectionRepo)
    {
        _service = service;
        _selectionRepo = selectionRepo;
        InitializeButtons(ingredients);
        ApplySavedSelections();
        _resetBtn = new ResetButton(1000, 20);
        UpdateResults();
    }

    //method to initializ button and calculate position for each ingredient
    private void InitializeButtons(List<Ingredient> ingredients)
    {
        for (int i = 0; i < ingredients.Count; i++)
        {
            int row = i / _cols;
            int col = i % _cols;
            float x = _startX + col * (_buttonWidth + _hGap);
            float y = _startY + row * (_buttonHeight + _vGap);

            _buttons.Add(new IngredientButton(ingredients[i], x, y));
        }
    }
    //hndle input method
    public void HandleInput()
    {
        Point2D mouse = SplashKit.MousePosition();
        bool leftClick = SplashKit.MouseClicked(MouseButton.LeftButton);

        //if reset is clicked, deselect all ingredients and clear results
        if (_resetBtn.IsClicked(mouse, leftClick))
        {
            ResetAll();
            return;
        }

        //Only do selection logic when a click happened
        if (!leftClick) return;

        //if mouse is clicked over Ingredient button,  toggle iseleected and update results
        foreach (var btn in _buttons)
        {
            if (btn.HitTest(mouse))
            {
                btn.IsSelected = !btn.IsSelected;
                _selectionRepo.SetSelected(btn.Ingredient.Id, btn.IsSelected);
                UpdateResults();
                break; //prevent multiple toggles from one click
            }
        }
    }

    //reset all method
    private void ResetAll()
    {
        foreach (var btn in _buttons) btn.IsSelected = false;
        _results.Clear();
        //clear saved selections
         _selectionRepo.ClearAll();
    }
    //apply saved selections method
    private void ApplySavedSelections()
    {
        var selectedIds = _selectionRepo.LoadSelectedIngredientIds();

        foreach (var btn in _buttons)
        {
            if (btn.Ingredient.Id != 0 && selectedIds.Contains(btn.Ingredient.Id))
            {
                btn.IsSelected = true;
            }
        }
    }

    //update result methods
    private void UpdateResults()
    {
        //make a hashset of selected ingredients
        HashSet<Ingredient> selected = new HashSet<Ingredient>();

        foreach (IngredientButton btn in _buttons)
        {
            //if button is selecte its Ingredient is added to the HashSet
            if (btn.IsSelected)
            {
                selected.Add(btn.Ingredient);
            }
        }

        //Clear old results
        _results.Clear();

        //if nothing selected then stop
        if (selected.Count == 0)
        {
            return;
        }

        //look for best matches
        List<MatchInfo> matches = _service.FindBestMatches(selected, 3);

        //start drawing result cards below the last button
        float lastButtonY = 0;

        if (_buttons.Count > 0)
        {
            IngredientButton lastButton = _buttons[_buttons.Count - 1];
            lastButtonY = lastButton.Y + lastButton.Height;
        }

        float currentY = lastButtonY + 50;

        //Create cards for each match and place them vertically
        foreach (MatchInfo match in matches)
        {
            RecipeResultCard card = new RecipeResultCard(match, _startX, currentY);
            _results.Add(card);

            currentY = currentY + card.Height + 20;
        }
    }

    public void Draw()
    {
        SplashKit.FillRectangle(Color.RGBColor(50, 100, 200), 0, 0, 1200, 80);
        SplashKit.DrawText("Ready to help you", Color.White, "Arial", 32, 50, 25);
        SplashKit.DrawText("Select ingredients to see best food you can cook!", Color.RGBColor(200, 220, 255), "Arial", 16, 350, 38);

        _resetBtn.Draw();
        foreach (var btn in _buttons) btn.Draw();

        if (_results.Count > 0)
        {
            SplashKit.DrawText("Best Matches:", Color.Black, "Arial", 20, _startX, _results[0].Y - 30);
            foreach (var card in _results) card.Draw();
        }
    }
}
