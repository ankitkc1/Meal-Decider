 using SplashKitSDK;

namespace MealDecider;
public class IngredientButton : UIComponent
{
    public Ingredient Ingredient { get; }
    public bool IsSelected { get; set; }
    
    //colors selected changes to green
    private static Color _selectedColor = Color.RGBColor(102, 204, 153);
    private static Color _hoverColor = Color.RGBColor(230, 230, 245);

    public IngredientButton(Ingredient ingredient, float x, float y) 
        : base(x, y, 160, 40) //button size
    {
        Ingredient = ingredient;
    }

    //overriding abstract draw
    public override void Draw()
    {
        Point2D mouse = SplashKit.MousePosition();
        bool hover = HitTest(mouse);

        Color bg = IsSelected ? _selectedColor : (hover ? _hoverColor : Color.White);
        Color border = IsSelected ? Color.DarkGreen : Color.Gray;
        Color textC = IsSelected ? Color.DarkGreen : Color.Black;

        DrawRoundedRect(bg, border);

        string text = (IsSelected ? " ! " : "") + char.ToUpper(Ingredient.Name[0]) + Ingredient.Name.Substring(1);
        
        //aligning text in centre
        int textWidth = text.Length * 8; 
        SplashKit.DrawText(text, textC, "Arial", 14, X + (Width - textWidth) / 2, Y + 12);
    }
}



