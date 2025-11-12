using GeometryLib;

namespace GeometryLib.Tests;

public class Point2DTests
{
    [Theory]
    [MemberData(nameof(DistanceToTestData))]
    public void Can_calculate_distance(Point2D a, Point2D b, double expected)
    {
        Assert.Equal(expected, a.DistanceTo(b), Point2D.Precision);
        Assert.Equal(expected, b.DistanceTo(a), Point2D.Precision);
    }

    public static TheoryData<Point2D, Point2D, double> DistanceToTestData()
    {
        return new TheoryData<Point2D, Point2D, double>
        {
            { new Point2D(0, 0), new Point2D(0, 0), 0 },
            { new Point2D(0, 0), new Point2D(3, 0), 3 },
            { new Point2D(0, 0), new Point2D(0, 4), 4 },
            { new Point2D(1, 1), new Point2D(4, 5), 5 },
            { new Point2D(-1, -1), new Point2D(2, 3), 5 },
        };
    }

    [Theory]
    [MemberData(nameof(EqualityTestData))]
    public void Can_check_equality(Point2D a, Point2D b, bool expected)
    {
        Assert.Equal(expected, a.Equals(b));
        Assert.Equal(expected, b.Equals(a));
        Assert.Equal(expected, a == b);
        Assert.Equal(expected, b == a);
        Assert.Equal(!expected, a != b);
        Assert.Equal(!expected, b != a);
    }

    public static TheoryData<Point2D, Point2D, bool> EqualityTestData()
    {
        return new TheoryData<Point2D, Point2D, bool>
        {
            { new Point2D(0, 0), new Point2D(0, 0), true },
            { new Point2D(1, 2), new Point2D(1, 2), true },
            { new Point2D(1, 2), new Point2D(1, 3), false },
            { new Point2D(1, 2), new Point2D(2, 2), false },
            { new Point2D(1.00000000001, 2), new Point2D(1, 2), true }, // Within tolerance
        };
    }
}