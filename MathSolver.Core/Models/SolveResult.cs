using MathSolver.Core.Drawing;

namespace MathSolver.Core.Models;

public class SolveResult
{
    public bool Success { get; set; }

    public string? ErrorMessage { get; set; }

    public List<string> Steps { get; } = new();

    public DrawScene Scene { get; set; } = new();

    public PlotOptions Options { get; set; } = new();

    public static SolveResult Ok(DrawScene scene, PlotOptions? options = null)
        => new()
        {
            Success = true,
            Scene = scene,
            Options = options ?? new PlotOptions()
        };

    public static SolveResult Fail(string message)
        => new() { Success = false, ErrorMessage = message };
}