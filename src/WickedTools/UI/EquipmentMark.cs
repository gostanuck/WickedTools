namespace WickedTools.UI;

// Original cuirass, shared by the Unity texture and the desktop preview.
// Outline one half on a 24-unit grid and reflect it across the breastbone.
internal static class EquipmentMark
{
    internal const int Size=96;
    private static readonly (float X,float Y)[] Shoulder =
    {
        (7.8f,2.7f),(10.6f,4.3f),(11.7f,8.2f),(7.3f,9.5f),(5.9f,6.3f)
    };
    private static readonly (float X,float Y)[] Chest =
    {
        (0,5.4f),(2.2f,4.5f),(3.6f,1.5f),(6.3f,2.2f),(4.4f,6.4f),
        (6.7f,11.1f),(5.1f,15.8f),(0,17.7f)
    };
    private static readonly (float X,float Y)[] Waist =
    {
        (0,19.3f),(5.2f,17.4f),(6.2f,20.5f),(0,22.6f)
    };

    internal static bool Pixel(int column,int row)
    {
        float x=Math.Abs((column+.5f)*24/Size-12),y=(row+.5f)*24/Size;
        if(Inside(Shoulder,x,y) || Inside(Waist,x,y))return true;
        if(!Inside(Chest,x,y))return false;
        // Carve a chevron through the chest plate so it reads at small sizes.
        float seam=y+x*.62f;
        return x>4.4f || seam<11.3f || seam>13.2f;
    }

    private static bool Inside((float X,float Y)[] outline,float x,float y)
    {
        bool inside=false;
        var a=outline[^1];
        foreach(var b in outline)
        {
            if((a.Y>y)!=(b.Y>y) && x<a.X+(y-a.Y)*(b.X-a.X)/(b.Y-a.Y))
                inside=!inside;
            a=b;
        }
        return inside;
    }
}
