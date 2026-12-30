namespace WickedTools.UI;

// Both masks share the same center and outer bounds on a 24-unit grid.
internal static class HeaderIcons
{
    internal const int Size = 96;
    private static float Coordinate(int pixel) => (pixel + .5f) * 24 / Size - 12;

    internal static bool Settings(int column, int row)
    {
        float x = Coordinate(column), y = Coordinate(row);
        float radius = MathF.Sqrt(x*x + y*y);
        if (radius < 4 || radius > 11.5f) return false;
        if (radius <= 8.7f) return true;
        float angle = MathF.IEEERemainder(MathF.Atan2(y,x), MathF.PI/4);
        return MathF.Abs(angle) < .32f - (radius - 8.7f) * .06f;
    }

    internal static bool Close(int column, int row)
    {
        // Mirror one round-ended diagonal into all four quadrants.
        float x = MathF.Abs(Coordinate(column)), y = MathF.Abs(Coordinate(row));
        float t = MathF.Min((x+y)/2, 9.75f);
        return (x-t)*(x-t) + (y-t)*(y-t) <= 1.75f*1.75f;
    }
}
