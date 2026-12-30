namespace WickedTools.Core;

// Unity UI text uses a top-left pivot here. Positive Y points up, so the
// centre of the label is (width/2, -height/2) in generated vertex space.
internal struct InkBounds
{
    private float _left, _right, _bottom, _top;
    private bool _hasInk;

    internal void AddQuad(float x0,float y0,float x2,float y2)
    {
        // Spaces, line breaks and the generator's trailing quad have no area.
        if (x0==x2 || y0==y2 || !float.IsFinite(x0+y0+x2+y2)) return;
        float left=Math.Min(x0,x2), right=Math.Max(x0,x2);
        float bottom=Math.Min(y0,y2), top=Math.Max(y0,y2);
        _left=_hasInk ? Math.Min(_left,left) : left;
        _right=_hasInk ? Math.Max(_right,right) : right;
        _bottom=_hasInk ? Math.Min(_bottom,bottom) : bottom;
        _top=_hasInk ? Math.Max(_top,top) : top;
        _hasInk=true;
    }

    internal (int X,int Y)? Offset(float width,float height,float pixelsPerUnit)
    {
        if (!_hasInk || width<=0 || height<=0 || !float.IsFinite(pixelsPerUnit) || pixelsPerUnit<=0) return null;
        float dx=(width-(_left+_right)/pixelsPerUnit)*.5f;
        float dy=(-height-(_top+_bottom)/pixelsPerUnit)*.5f;
        if (!float.IsFinite(dx+dy) || Math.Abs(dx)>width/2 || Math.Abs(dy)>height/2) return null;
        return ((int)MathF.Round(dx),(int)MathF.Round(dy));
    }
}
