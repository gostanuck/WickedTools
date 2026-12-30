using UnityEngine;
using WickedTools.Core;
using D=System.Drawing;
namespace WickedTools.UI;

// Only the Canvas backend is substituted. All widget calls originate in ItemWindow.
internal sealed class Overlay : IDisposable
{
    public static int Width=1280,Height=800;
    public static float Scale;
    public static Vector2 Origin;
    public D.Bitmap Frame=null!;
    D.Graphics g=null!;
    readonly Dictionary<(int,bool),D.Font> fonts=new();
    readonly Dictionary<Color,D.SolidBrush> brushes=new();
    readonly Dictionary<(string,Color),D.Bitmap> icons=new();
    public int MinimumScale=>Editing.MinimumScale(Width,Height);
    int shift;
    public Vector2 Mouse=>new(Input.Point.x-shift/Scale,Input.Point.y);
    public bool Clicked=>Input.GetMouseButtonDown(0);
    public bool PointerMoved {get;private set;}
    public bool Moved {get;private set;}
    Vector2 last;
    public int Paints,Overflow;
    public readonly List<string> Labels=new();
    public readonly List<string> DrawnIcons=new();
    public readonly List<(string Text,Rect Area,bool Right,Color Tint)> Layout=new();
    public void SetVisible(bool visible){}
    // Preview draws directly in absolute panel coordinates.
    public void BeginTooltip(int x,int y){}
    public void EndTooltip(){}
    public void Begin(float w,float h,int percent,bool reduced,float offsetX)
    {
        float next=Editing.Scale(Width,Height,percent);
        int dx=(int)MathF.Round(offsetX*next);
        PointerMoved=last!=Input.Point;
        Moved=PointerMoved || dx!=shift || next!=Scale || Frame?.Width!=Width || Frame?.Height!=Height;
        last=Input.Point;
        shift=dx;
        Scale=next;
        Origin=new(MathF.Round(Width/2f-w*Scale/2),MathF.Round(Height/2f-h*Scale/2));
        if(Frame?.Width==Width && Frame.Height==Height)return;
        g?.Dispose(); Frame?.Dispose();
        Frame=new(Width,Height);
        g=D.Graphics.FromImage(Frame);
        g.TextRenderingHint=D.Text.TextRenderingHint.AntiAliasGridFit;
    }
    public void Dim()
    {
        g.Clear(D.Color.FromArgb(13,18,16));
        Labels.Clear(); Layout.Clear(); DrawnIcons.Clear(); Overflow=0; Paints++;
    }
    D.Rectangle Bounds(Rect r,int pad=0)
    {
        int P(float x)=>(int)Math.Round(x*Scale);
        int x=P(r.x),y=P(r.y);
        return new((int)Origin.x+shift+x+P(pad),(int)Origin.y+y,Math.Max(1,P(r.x+r.width)-x-2*P(pad)),Math.Max(1,P(r.y+r.height)-y));
    }
    D.SolidBrush Brush(Color c)
    {
        if(!brushes.TryGetValue(c,out var b)) brushes[c]=b=new(D.Color.FromArgb((int)(255*c.a),(int)(255*c.r),(int)(255*c.g),(int)(255*c.b)));
        return b;
    }
    public void Brand(Rect r,Color c)
    {
        DrawnIcons.Add("logo");
        if(!icons.TryGetValue(("logo",c),out var logo))
        {
            using var stream=typeof(Overlay).Assembly.GetManifestResourceStream("WickedTools.Logo")!;
            icons[("logo",c)]=logo=new(280,210);
            var tint=Brush(c).Color;
            for(int y=0;y<210;y++) for(int x=0;x<280;x++)
                logo.SetPixel(x,y,D.Color.FromArgb(stream.ReadByte(),tint));
        }
        DrawIcon(r,logo);
    }
    public void EquipmentIcon(Rect r,Color c)=>Icon(r,c,"equipment",EquipmentMark.Size,EquipmentMark.Pixel);
    public void CoinIcon(Rect r,Color c)=>Icon(r,c,"coin",CoinMark.Size,CoinMark.Pixel);
    public void WarningIcon(Rect r,Color c)=>Icon(r,c,"warning",WarningCircle.Size,WarningCircle.Pixel);
    public void SettingsIcon(Rect r,Color c)=>Icon(r,c,"settings",HeaderIcons.Size,HeaderIcons.Settings);
    public void CloseIcon(Rect r,Color c)=>Icon(r,c,"close",HeaderIcons.Size,HeaderIcons.Close);
    void Icon(Rect r,Color c,string name,int size,Func<int,int,bool> pixel)
    {
        DrawnIcons.Add(name);
        if(!icons.TryGetValue((name,c),out var icon))
        {
            icons[(name,c)]=icon=new(size,size);
            var tint=Brush(c).Color;
            for(int y=0;y<size;y++)for(int x=0;x<size;x++)
                if(pixel(x,y))icon.SetPixel(x,y,tint);
        }
        DrawIcon(r,icon);
    }
    void DrawIcon(Rect r,D.Bitmap icon)
    {
        var mode=g.InterpolationMode;
        g.InterpolationMode=D.Drawing2D.InterpolationMode.HighQualityBicubic;
        g.DrawImage(icon,Bounds(r));
        g.InterpolationMode=mode;
    }
    public void Fill(Rect r,Color c,object? sprite=null)=>g.FillRectangle(Brush(c),Bounds(r));
    public void Inset(Rect r,Color color)
    {
        var b=Bounds(r);
        int px=Math.Max(1,(int)Math.Round(Scale));
        b.Inflate(-px,-px);
        g.FillRectangle(Brush(color),b);
    }
    public void Label(Rect r,string value,Color color,int size,bool center=false,bool serif=false,int padding=0,bool right=false)
    {
        if(string.IsNullOrWhiteSpace(value))return;
        Labels.Add(value);
        Layout.Add((value,r,right,color));
        var b=Bounds(r,padding);
        using var fmt=new D.StringFormat(D.StringFormat.GenericTypographic)
        {Alignment=right?D.StringAlignment.Far:center?D.StringAlignment.Center:D.StringAlignment.Near,LineAlignment=D.StringAlignment.Center,Trimming=D.StringTrimming.EllipsisCharacter};
        for(int px=Math.Max(10,(int)Math.Round(size*Scale));;px--)
        {
            if(!fonts.TryGetValue((px,serif),out var font))
                fonts[(px,serif)]=font=new(serif?"Georgia":"Segoe UI",px,D.GraphicsUnit.Pixel);
            var extent=g.MeasureString(value,font,b.Width,fmt);
            if(extent.Height>b.Height+1 && px>Math.Max(10,(int)Math.Round(11*Scale))) continue;
            if(extent.Height>b.Height+1) Overflow++;
            g.DrawString(value,font,Brush(color),b,fmt);
            break;
        }
    }
    public void End(){}
    public void Dispose()
    {
        foreach(var f in fonts.Values)f.Dispose();
        foreach(var b in brushes.Values)b.Dispose();
        foreach(var icon in icons.Values)icon.Dispose();
        g?.Dispose();Frame?.Dispose();
    }
}
