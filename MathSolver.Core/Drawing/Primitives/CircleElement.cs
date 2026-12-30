using MathSolver.Core.Models;

namespace MathSolver.Core.Drawing.Primitives;

public class CircleElement : SceneElement
{
    public Point2D Center { get; }
    public double Radius { get; }

    public CircleElement(Point2D center, double radius, SceneStyle? style = null)
    {
        Center = center;
        Radius = radius;
        if (style != null) Style = style;
    }

    public override void ContributeToBounds(Bounds2D bounds)
    {
        bounds.Include(new Point2D(Center.X - Radius, Center.Y - Radius));
        bounds.Include(new Point2D(Center.X + Radius, Center.Y + Radius));
    }
}