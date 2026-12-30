using MathSolver.Core.Models;

namespace MathSolver.Core.Drawing.Primitives;

public class AngleArcElement : SceneElement
{
    public Point2D Vertex { get; }
    public Point2D RayPoint1 { get; }
    public Point2D RayPoint2 { get; }

    public double Radius { get; }

    public AngleArcElement(Point2D vertex, Point2D rayPoint1, Point2D rayPoint2,
        double radius, SceneStyle? style = null)
    {
        Vertex = vertex;
        RayPoint1 = rayPoint1;
        RayPoint2 = rayPoint2;
        Radius = radius;
        if (style != null) Style = style;
    }

    public override void ContributeToBounds(Bounds2D bounds)
    {
        bounds.Include(Vertex);
        bounds.Include(RayPoint1);
        bounds.Include(RayPoint2);
    }
}