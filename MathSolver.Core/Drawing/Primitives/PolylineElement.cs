using MathSolver.Core.Models;

namespace MathSolver.Core.Drawing.Primitives;

public class PolylineElement : SceneElement
{
    public List<Point2D> Points { get; }

    public PolylineElement(IEnumerable<Point2D> points, SceneStyle? style = null)
    {
        Points = new List<Point2D>(points);
        if (style != null) Style = style;
    }

    public override void ContributeToBounds(Bounds2D bounds)
    {
        foreach (var p in Points) bounds.Include(p);
    }
}