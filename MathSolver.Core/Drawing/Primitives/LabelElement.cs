using MathSolver.Core.Models;

namespace MathSolver.Core.Drawing.Primitives;

public class LabelElement : SceneElement
{
    public Point2D Position { get; }
    public string Text { get; }

    public double OffsetX { get; set; }
    public double OffsetY { get; set; }

    public double FontSize { get; set; } = 14;

    public LabelElement(Point2D position, string text,
        double offsetX = 0, double offsetY = 0, SceneStyle? style = null)
    {
        Position = position;
        Text = text;
        OffsetX = offsetX;
        OffsetY = offsetY;
        if (style != null) Style = style;
    }

    public override void ContributeToBounds(Bounds2D bounds)
    {
        bounds.Include(Position);
    }
}