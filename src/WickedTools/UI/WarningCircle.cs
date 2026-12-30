namespace WickedTools.UI;

// Phosphor WarningCircle (regular), expressed in the original 256-unit coordinates.
// https://github.com/phosphor-icons/core/blob/main/assets/regular/warning-circle.svg
internal static class WarningCircle
{
    internal const int Size = 96;

    internal static bool Pixel(int column, int row)
    {
        float x = (column + .5f) * 256 / Size - 128;
        float y = (row + .5f) * 256 / Size;
        float radiusSquared = x*x + (y-128)*(y-128);
        float stem = y - Math.Clamp(y,80,136);
        return (radiusSquared >= 88*88 && radiusSquared <= 104*104)
            || x*x + stem*stem <= 8*8
            || x*x + (y-172)*(y-172) <= 12*12;
    }
}
