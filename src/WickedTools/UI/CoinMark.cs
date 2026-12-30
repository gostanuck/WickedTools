namespace WickedTools.UI;

internal static class CoinMark
{
    internal const int Size = 96;

    internal static bool Pixel(int column, int row)
    {
        float x = MathF.Abs(column + .5f - Size/2), y = MathF.Abs(row + .5f - Size/2);
        float radius = x*x + y*y;
        if (radius > 40*40) return false;
        if (radius >= 35*35) return true;
        if (radius > 31*31) return false;
        float diamond = x * 1.45f + y;
        return diamond < 11 || diamond > 21;
    }
}
