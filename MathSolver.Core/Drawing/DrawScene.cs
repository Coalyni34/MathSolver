using MathSolver.Core.Models;

namespace MathSolver.Core.Drawing;

public class DrawScene
{
    public List<SceneElement> Elements { get; } = new();

    public Bounds2D Bounds { get; private set; } = new();

    public DrawScene Add(SceneElement element)
    {
        Elements.Add(element);
        element.ContributeToBounds(Bounds);
        return this;
    }

    public void RecomputeBounds()
    {
        var bounds = new Bounds2D();
        foreach (var e in Elements)
            e.ContributeToBounds(bounds);
        Bounds = bounds;
    }
}