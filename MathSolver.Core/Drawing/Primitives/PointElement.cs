using MathSolver.Core.Models;

namespace MathSolver.Core.Drawing.Primitives;

public class PointElement : SceneElement
{
    public Point2D Position { get; }

    public double SizeHint { get; set; } = 5;

    public PointElement(Point2D position, SceneStyle? style = null)
    {
        Position = position;
        if (style != null) Style = style;
    }

    public override void ContributeToBounds(Bounds2D bounds)
    {
        bounds.Include(Position);
    }
}