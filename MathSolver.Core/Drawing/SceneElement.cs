using MathSolver.Core.Models;

namespace MathSolver.Core.Drawing;

public abstract class SceneElement
{
    public SceneStyle Style { get; set; } = SceneStyle.Default;

    public abstract void ContributeToBounds(Bounds2D bounds);
}