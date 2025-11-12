using GeometryLib;

namespace GeometryLib.Tests;

public class Rectangle2DTests
{
    [Fact]
    public void Can_create_valid_rectangle()
    {
        Point2D topLeft = new Point2D(0, 5);
        Point2D bottomRight = new Point2D(10, 0);

        Rectangle2D rect = new Rectangle2D(topLeft, bottomRight);

        Assert.Equal(topLeft, rect.TopLeft);
        Assert.Equal(bottomRight, rect.BottomRight);

        Assert.Equal(10, rect.Width);
        Assert.Equal(5, rect.Height);
    }

    [Theory]
    [MemberData(nameof(InvalidRectangleData))]
    public void Cannot_create_invalid_rectangle(Point2D topLeft, Point2D bottomRight)
    {
        Assert.Throws<ArgumentException>(() => new Rectangle2D(topLeft, bottomRight));
    }

    public static TheoryData<Point2D, Point2D> InvalidRectangleData()
    {
        return new TheoryData<Point2D, Point2D>
        {
            { new Point2D(10, 5), new Point2D(0, 0) }, // Negative width
            { new Point2D(0, 0), new Point2D(10, 5) }, // Negative height
            { new Point2D(10, 0), new Point2D(0, 5) }, // Both negative
            { new Point2D(0, 0), new Point2D(0, 5) }, // Zero width
            { new Point2D(0, 5), new Point2D(10, 5) }, // Zero height
        };
    }

    [Theory]
    [MemberData(nameof(GeometryPropertiesTestData))]
    public void Can_calculate_geometry_properties(Point2D topLeft, Point2D bottomRight, double expectedArea, double expectedPerimeter, double expectedDiagonal, Point2D expectedCenter)
    {
        Rectangle2D rect = new Rectangle2D(topLeft, bottomRight);

        Assert.Equal(expectedArea, rect.Area, Point2D.Precision);
        Assert.Equal(expectedPerimeter, rect.Perimeter, Point2D.Precision);
        Assert.Equal(expectedDiagonal, rect.Diagonal, Point2D.Precision);
        Assert.Equal(expectedCenter, rect.Center);
    }

    public static TheoryData<Point2D, Point2D, double, double, double, Point2D> GeometryPropertiesTestData()
    {
        return new TheoryData<Point2D, Point2D, double, double, double, Point2D>
        {
            { new Point2D(0, 4), new Point2D(3, 0), 12, 14, 5, new Point2D(1.5, 2) },
            { new Point2D(1, 5), new Point2D(4, 2), 9, 12, Math.Sqrt(18), new Point2D(2.5, 3.5) },
            { new Point2D(-2, 3), new Point2D(2, -1), 16, 16, Math.Sqrt(32), new Point2D(0, 1) },
        };
    }

    [Theory]
    [MemberData(nameof(ContainsTestData))]
    public void Can_check_point_containment(Rectangle2D rect, Point2D point, bool expected)
    {
        Assert.Equal(expected, rect.Contains(point));
    }

    public static TheoryData<Rectangle2D, Point2D, bool> ContainsTestData()
    {
        Rectangle2D rect = new Rectangle2D(new Point2D(0, 4), new Point2D(3, 0));

        return new TheoryData<Rectangle2D, Point2D, bool>
        {
            { rect, new Point2D(1, 2), true },
            { rect, new Point2D(0, 4), true }, // On edge
            { rect, new Point2D(3, 0), true }, // On edge
            { rect, new Point2D(1.5, 2), true }, // Inside
            { rect, new Point2D(-1, 2), false }, // Outside left
            { rect, new Point2D(4, 2), false }, // Outside right
            { rect, new Point2D(1, 5), false }, // Outside top
            { rect, new Point2D(1, -1), false }, // Outside bottom
        };
    }

    [Theory]
    [MemberData(nameof(IntersectsTestData))]
    public void Can_check_intersection(Rectangle2D a, Rectangle2D b, bool expected)
    {
        Assert.Equal(expected, a.IntersectsWith(b));
        Assert.Equal(expected, b.IntersectsWith(a)); // Should be commutative
    }

    public static TheoryData<Rectangle2D, Rectangle2D, bool> IntersectsTestData()
    {
        Rectangle2D baseRect = new Rectangle2D(new Point2D(0, 4), new Point2D(4, 0));

        return new TheoryData<Rectangle2D, Rectangle2D, bool>
        {
            { baseRect, new Rectangle2D(new Point2D(1, 3), new Point2D(3, 1)), true }, // Inside
            { baseRect, new Rectangle2D(new Point2D(2, 5), new Point2D(6, 3)), true }, // Top overlap
            { baseRect, new Rectangle2D(new Point2D(-2, 3), new Point2D(2, 1)), true }, // Left overlap
            { baseRect, new Rectangle2D(new Point2D(5, 4), new Point2D(9, 0)), false }, // No overlap
            { baseRect, new Rectangle2D(new Point2D(0, 4), new Point2D(4, 0)), true }, // Same rectangle
            { baseRect, new Rectangle2D(new Point2D(4, 4), new Point2D(8, 0)), true }, // Touching edge
        };
    }

    [Theory]
    [MemberData(nameof(BoundingBoxTestData))]
    public void Can_calculate_bounding_box(Point2D[] points, Rectangle2D expected)
    {
        Rectangle2D result = Rectangle2D.GetBoundingBox(points);
        Assert.Equal(expected, result);
    }

    public static TheoryData<Point2D[], Rectangle2D> BoundingBoxTestData()
    {
        return new TheoryData<Point2D[], Rectangle2D>
        {
            {
                [new Point2D(1, 2), new Point2D(3, 4), new Point2D(2, 1)],
                new Rectangle2D(new Point2D(1, 4), new Point2D(3, 1))
            },
            {
                [new Point2D(0, 0), new Point2D(5, 5)],
                new Rectangle2D(new Point2D(0, 5), new Point2D(5, 0))
            },
            {
                [new Point2D(-1, -2), new Point2D(2, 3)],
                new Rectangle2D(new Point2D(-1, 3), new Point2D(2, -2))
            },
        };
    }

    [Fact]
    public void Cannot_create_bounding_box_with_null_points()
    {
        Assert.Throws<ArgumentNullException>(() => Rectangle2D.GetBoundingBox(null!));
    }

    [Fact]
    public void Cannot_create_bounding_box_with_empty_points()
    {
        Assert.Throws<ArgumentException>(() => Rectangle2D.GetBoundingBox(Array.Empty<Point2D>()));
    }
}