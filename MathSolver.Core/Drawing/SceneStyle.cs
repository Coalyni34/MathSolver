namespace MathSolver.Core.Drawing;

public enum SceneColor
{
    Black,
    Blue,
    Red,
    Gray,
    Green,
    Orange,
    Purple,
    LightBlue
}

public class SceneStyle
{
    public SceneColor StrokeColor { get; set; } = SceneColor.Black;
    public SceneColor FillColor { get; set; } = SceneColor.LightBlue;
    public double StrokeWidth { get; set; } = 2.0;
    public bool Dashed { get; set; } = false;
    public bool Filled { get; set; } = false;

    public static SceneStyle Default => new();

    public static SceneStyle DashedGray => new()
    {
        StrokeColor = SceneColor.Gray,
        Dashed = true,
        StrokeWidth = 1.0
    };
}