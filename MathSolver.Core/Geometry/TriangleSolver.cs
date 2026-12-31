using MathSolver.Core.Drawing;
using MathSolver.Core.Drawing.Primitives;
using MathSolver.Core.Models;

namespace MathSolver.Core.Geometry;

public static class TriangleSolver
{
    private const double Eps = 1e-6;

    public static SolveResult SolveSSS(double a, double b, double c)
    {
        if (double.IsNaN(a) || double.IsNaN(b) || double.IsNaN(c) ||
            double.IsInfinity(a) || double.IsInfinity(b) || double.IsInfinity(c))
            return SolveResult.Fail("Некорректные входные данные.");

        if (a <= 0 || b <= 0 || c <= 0)
            return SolveResult.Fail("Стороны должны быть положительными.");

        if (a + b <= c || a + c <= b || b + c <= a)
            return SolveResult.Fail("Треугольник с такими сторонами не существует.");

        double angleA = Math.Acos(Clamp((b * b + c * c - a * a) / (2 * b * c))) * 180 / Math.PI;
        double angleB = Math.Acos(Clamp((a * a + c * c - b * b) / (2 * a * c))) * 180 / Math.PI;
        double angleC = 180 - angleA - angleB;

        double p = (a + b + c) / 2;
        double area = Math.Sqrt(p * (p - a) * (p - b) * (p - c));

        double angleARad = angleA * Math.PI / 180;
        var A = new Point2D(0, 0);
        var B = new Point2D(c, 0);
        var C = new Point2D(b * Math.Cos(angleARad), b * Math.Sin(angleARad));

        var scene = BuildScene(A, B, C, a, b, c);

        var result = SolveResult.Ok(scene, new PlotOptions { ShowAxes = false });
        result.Steps.Add($"Стороны: a={a}, b={b}, c={c}");
        result.Steps.Add($"∠A = {angleA:F2}°, ∠B = {angleB:F2}°, ∠C = {angleC:F2}°");
        result.Steps.Add($"Площадь = {area:F3}, периметр = {a + b + c:F3}");

        if (Math.Abs(angleA - 90) < 1e-3) result.Steps.Add("Треугольник прямоугольный: ∠A = 90°.");
        if (Math.Abs(angleB - 90) < 1e-3) result.Steps.Add("Треугольник прямоугольный: ∠B = 90°.");
        if (Math.Abs(angleC - 90) < 1e-3) result.Steps.Add("Треугольник прямоугольный: ∠C = 90°.");

        return result;
    }

    private static DrawScene BuildScene(
        Point2D A, Point2D B, Point2D C,
        double a, double b, double c)
    {
        var scene = new DrawScene();

        scene.Add(new PolygonElement(
            new[] { A, B, C },
            new SceneStyle { StrokeColor = SceneColor.Blue, StrokeWidth = 2 }));

        scene.Add(new PointElement(A));
        scene.Add(new PointElement(B));
        scene.Add(new PointElement(C));

        scene.Add(new LabelElement(A, "A", -14, -14));
        scene.Add(new LabelElement(B, "B",  10, -14));
        scene.Add(new LabelElement(C, "C",  10,  10));

        scene.Add(new LabelElement(Midpoint(B, C), $"a={a:0.##}",   8,  4));
        scene.Add(new LabelElement(Midpoint(A, C), $"b={b:0.##}", -28,  4));
        scene.Add(new LabelElement(Midpoint(A, B), $"c={c:0.##}",   0, 10));

        BuildEqualityMarks(scene, A, B, C, a, b, c);

        return scene;
    }

    private static void BuildEqualityMarks(
        DrawScene scene,
        Point2D A, Point2D B, Point2D C,
        double a, double b, double c)
    {
        bool bcEqualsCa = Math.Abs(a - b) < Eps; 
        bool caEqualsAb = Math.Abs(b - c) < Eps; 
        bool bcEqualsAb = Math.Abs(a - c) < Eps; 
        bool equilateral = bcEqualsCa && caEqualsAb && bcEqualsAb;

        double minSide = Math.Min(a, Math.Min(b, c));
        double arcRadius = Math.Max(minSide * 0.15, 0.3);

        if (equilateral)
        {
            AddTickMarks(scene, A, B, 3);
            AddTickMarks(scene, B, C, 3);
            AddTickMarks(scene, C, A, 3);

            AddAngleArc(scene, A, B, C, arcRadius);
            AddAngleArc(scene, B, C, A, arcRadius);
            AddAngleArc(scene, C, A, B, arcRadius);
            return;
        }

        if (bcEqualsCa)
        {
            AddTickMarks(scene, B, C, 2);
            AddTickMarks(scene, C, A, 2);

            AddAngleArc(scene, A, B, C, arcRadius);
            AddAngleArc(scene, B, C, A, arcRadius);
        }
        else if (caEqualsAb)
        {
            AddTickMarks(scene, C, A, 2);
            AddTickMarks(scene, A, B, 2);

            AddAngleArc(scene, B, C, A, arcRadius);
            AddAngleArc(scene, C, A, B, arcRadius);
        }
        else if (bcEqualsAb)
        {
            AddTickMarks(scene, B, C, 2);
            AddTickMarks(scene, A, B, 2);

            AddAngleArc(scene, A, B, C, arcRadius);
            AddAngleArc(scene, C, A, B, arcRadius);
        }
    }

    private static void AddTickMarks(DrawScene scene, Point2D p1, Point2D p2, int count)
    {
        scene.Add(new TickMarkElement(p1, p2, count,
            new SceneStyle { StrokeColor = SceneColor.Black, StrokeWidth = 1.5 }));
    }

    private static void AddAngleArc(
        DrawScene scene, Point2D vertex, Point2D ray1, Point2D ray2, double radius)
    {
        scene.Add(new AngleArcElement(vertex, ray1, ray2, radius,
            new SceneStyle { StrokeColor = SceneColor.Red, StrokeWidth = 1.5 }));
    }

    private static Point2D Midpoint(Point2D p, Point2D q)
        => new((p.X + q.X) / 2, (p.Y + q.Y) / 2);

    private static double Clamp(double value, double min = -1.0, double max = 1.0)
        => Math.Max(min, Math.Min(max, value));
}