using System.Diagnostics.CodeAnalysis;

namespace GeometryLib;

public class Rectangle2D
{
    public Rectangle2D(Point2D topLeft, Point2D bottomRight)
    {
        if (bottomRight.X <= topLeft.X || topLeft.Y <= bottomRight.Y)
        {
            throw new ArgumentException("Width and height must be positive");
        }

        TopLeft = topLeft;
        BottomRight = bottomRight;
    }

    public Point2D TopLeft { get; }

    public Point2D BottomRight { get; }

    public double Width => BottomRight.X - TopLeft.X;

    public double Height => TopLeft.Y - BottomRight.Y;

    public double Diagonal => TopLeft.DistanceTo(BottomRight);

    public Point2D Center => new Point2D(
        (TopLeft.X + BottomRight.X) / 2,
        (TopLeft.Y + BottomRight.Y) / 2);

    public double Area => Width * Height;

    public double Perimeter => 2 * (Width + Height);

    public bool Contains(Point2D p)
    {
        return p.X >= TopLeft.X && p.X <= BottomRight.X &&
               p.Y >= BottomRight.Y && p.Y <= TopLeft.Y;
    }

    public bool IntersectsWith(Rectangle2D other)
    {
        return TopLeft.X <= other.BottomRight.X &&
               BottomRight.X >= other.TopLeft.X &&
               TopLeft.Y >= other.BottomRight.Y &&
               BottomRight.Y <= other.TopLeft.Y;
    }

    public static Rectangle2D GetBoundingBox(IEnumerable<Point2D> points)
    {
        ArgumentNullException.ThrowIfNull(points);

        Point2D[] pointArray = points.ToArray();

        if (pointArray.Length == 0)
        {
            throw new ArgumentException("At least one point is required");
        }

        double minX = pointArray[0].X;
        double maxX = pointArray[0].X;
        double minY = pointArray[0].Y;
        double maxY = pointArray[0].Y;

        foreach (Point2D point in pointArray)
        {
            minX = Math.Min(minX, point.X);
            maxX = Math.Max(maxX, point.X);
            minY = Math.Min(minY, point.Y);
            maxY = Math.Max(maxY, point.Y);
        }

        return new Rectangle2D(new Point2D(minX, maxY), new Point2D(maxX, minY));
    }

    public override bool Equals([NotNullWhen(true)] object? obj)
    {
        return obj is Rectangle2D other &&
               TopLeft.Equals(other.TopLeft) &&
               BottomRight.Equals(other.BottomRight);
    }

    public override int GetHashCode()
    {
        return (TopLeft, BottomRight).GetHashCode();
    }

    public override string ToString()
    {
        return $"[{TopLeft} - {BottomRight}]";
    }
}