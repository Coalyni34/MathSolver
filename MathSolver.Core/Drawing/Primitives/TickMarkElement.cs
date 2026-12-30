using MathSolver.Core.Models;

namespace MathSolver.Core.Drawing.Primitives;

public class TickMarkElement : SceneElement
{
    public Point2D P1 { get; }
    public Point2D P2 { get; }

    public int Count { get; }

    public double TickSizeHint { get; set; } = 10;

    public TickMarkElement(Point2D p1, Point2D p2, int count = 1, SceneStyle? style = null)
    {
        P1 = p1;
        P2 = p2;
        Count = count;
        if (style != null) Style = style;
    }

    public override void ContributeToBounds(Bounds2D bounds)
    {
        bounds.Include(P1);
        bounds.Include(P2);
    }
}