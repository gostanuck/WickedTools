namespace WickedTools.Core;

internal enum LoadClass { Light, Medium, Heavy, Encumbered }
internal sealed record LoadReading(double Weight,double Capacity,LoadClass Class)
{
    internal double Ratio => Capacity>0 ? Weight/Capacity : 0;
    internal float Fill => (float)Math.Clamp(Ratio,0,1);
}

internal sealed record HeroValues(double Health,double Stamina,double Focus,LoadReading Load);
internal sealed record GearScaling(string Name,int Mask,string Stat,double? Current,double? Projected);
internal sealed record HeroPreview(HeroValues Current,HeroValues? Projected,GearScaling[] Gear);
