using SplashKitSDK;

namespace MealDecider;

//child class of UI component to represent recipe result card 
public class RecipeResultCard : UIComponent
{
    private readonly MatchInfo _match;


    //size of card
    public RecipeResultCard(MatchInfo match, float x, float y)
        : base(x, y, 1100, 0)
    {
        _match = match;
        //sets height based on whether ingredient is misssing
        Height = _match.MissingIngredients.Any() ? 100 : 80;
    }

    //ovveride abstract draw method
    public override void Draw()
    {
        DrawRoundedRect(Color.White, Color.LightGray, 12);

        SplashKit.DrawText(_match.Recipe.Name, Color.Black, "Arial", 22, X + 20, Y + 15);

        //determine color based on match percentage
        Color pColor = _match.MatchPercentage >= 100 ? Color.Green
                    : (_match.MatchPercentage > 50 ? Color.Orange : Color.Red);

        SplashKit.FillRectangle(pColor, X + 300, Y + 15, 60, 25);
        SplashKit.DrawText($"{_match.MatchPercentage:F0}%", Color.White, "Arial", 14, X + 310, Y + 20);

        float barMax = 400;
        float barActual = barMax * (float)(_match.MatchPercentage / 100.0);
        SplashKit.FillRectangle(Color.LightGray, X + 20, Y + 50, barMax, 8);
        SplashKit.FillRectangle(pColor, X + 20, Y + 50, barActual, 8);

        //matched ingredient
        string matchedText = "Matched: " + string.Join(", ", _match.MatchedIngredients.Select(i => i.Name));
        SplashKit.DrawText(matchedText, Color.Green, "Arial", 14, X + 450, Y + 45);

        if (_match.MissingIngredients.Any())
        {
            string missing = "Missing: " + string.Join(", ", _match.MissingIngredients.Select(i => i.Name));
            SplashKit.DrawText(missing, Color.Red, "Arial", 14, X + 450, Y + 55);
        }
        else
        {
            SplashKit.DrawText("Ready to cook!", Color.Green, "Arial", 14, X + 450, Y + 55);
        }
    }
}
