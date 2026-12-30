namespace MathSolver.Core.Models;

public class Bounds2D
{
    public double MinX { get; private set; }
    public double MaxX { get; private set; }
    public double MinY { get; private set; }
    public double MaxY { get; private set; }

    public bool IsEmpty { get; private set; } = true;
    
    public double Width => MaxX - MinX;
    public double Height => MaxY - MinY;
    public Point2D Center => new((MinX + MaxX) / 2, (MinY + MaxY) / 2);

    public Bounds2D() { }

    public Bounds2D(double minX, double maxX, double minY, double maxY)
    {
        MinX = minX;
        MaxX = maxX;
        MinY = minY;
        MaxY = maxY;
        IsEmpty = false;
    }

    public void Include(Point2D p)
    {
        if (IsEmpty)
        {
            MinX = MaxX = p.X;
            MinY = MaxY = p.Y;
            IsEmpty = false;
            return;
        }

        if (p.X < MinX) MinX = p.X;
        if (p.X > MaxX) MaxX = p.X;
        if (p.Y < MinY) MinY = p.Y;
        if (p.Y > MaxY) MaxY = p.Y;      
    }

    public void Include(Bounds2D other)
    {
        if (other.IsEmpty) return;
        Include(new Point2D(other.MinX, other.MinY));
        Include(new Point2D(other.MaxX, other.MaxY));
    }

    public void Expand(double margin)
    {
        if (IsEmpty) return;
        MinX -= margin;
        MaxX += margin;
        MinY -= margin;
        MaxY += margin;
    }
}