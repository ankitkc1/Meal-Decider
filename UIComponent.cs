using SplashKitSDK;

namespace MealDecider;

//abstract base class for all UI components
public abstract class UIComponent
{
    //store position and sizes
    public float X { get; protected set; }
    public float Y { get; protected set; }
    public float Width { get; protected set; }
    public float Height { get; protected set; }

    //can only be called by cild class to initialize positions and sizes
    protected UIComponent(float x, float y, float w, float h)
    {
        X = x; Y = y; Width = w; Height = h;
    }
    //all child classes to implement their own drawthod
    public abstract void Draw();

    //determines if mouse is over the ui component
    public bool HitTest(Point2D mousePos)
    {
        return mousePos.X >= X && mousePos.X <= X + Width
            && mousePos.Y >= Y && mousePos.Y <= Y + Height;
    }


    //helper method to draw rectangle ,,, preventing from repeating cdee
    protected void DrawRoundedRect(Color fill, Color border, float r = 8)
    {
        SplashKit.FillRectangle(fill, X + r, Y, Width - 2 * r, Height);
        SplashKit.FillRectangle(fill, X, Y + r, Width, Height - 2 * r);

        SplashKit.FillCircle(fill, X + r, Y + r, r);
        SplashKit.FillCircle(fill, X + Width - r, Y + r, r);
        SplashKit.FillCircle(fill, X + r, Y + Height - r, r);
        SplashKit.FillCircle(fill, X + Width - r, Y + Height - r, r);

        SplashKit.DrawRectangle(border, X, Y, Width, Height);
    }
}
