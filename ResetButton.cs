using SplashKitSDK;

namespace MealDecider;

//inherits from UI COmponent
public class ResetButton : UIComponent
{
    //constructor and thier position
    public ResetButton(float x, float y) : base(x, y, 120, 40) { }

    //override abstract draw metjod
    public override void Draw()
    {
        Point2D mouse = SplashKit.MousePosition();
        bool hovered = HitTest(mouse);

        //change color if hovered 
        Color bg = hovered ? Color.OrangeRed : Color.Orange;

        DrawRoundedRect(bg, Color.DarkRed);
        SplashKit.DrawText("Reset All", Color.White, "Arial", 14, X + 30, Y + 12);
    }

    //determine if buton is clicked
    public bool IsClicked(Point2D mouse, bool mouseLeftClickedThisFrame)
    {
        return mouseLeftClickedThisFrame && HitTest(mouse);
    }
}
