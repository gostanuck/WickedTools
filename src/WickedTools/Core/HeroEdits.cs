namespace WickedTools.Core;

internal sealed record Pool(string Name,long Current,long Max);
internal sealed record HeroDetails(int Minimum, int Maximum, int PerLevel, long[] Curve,
    Pool[] Pools, bool Alive, string[] Computed, long Rested);
internal sealed record HeroProgress(int Level,long Total,long InLevel,long Difference,int Points,int[] Attributes)
{
    internal bool Matches(HeroStats after) => Level==after.Level && InLevel==after.Experience &&
        Points==after.Points && Attributes.SequenceEqual(after.Attributes);
}
internal enum HeroAction { Progress, Redistribute, Restore }
internal sealed record HeroEdit(LocalTarget Owner, HeroStats Before, HeroAction Kind, long Target = 0,
    int[]? Delta = null, bool Focus = true);

internal static class HeroEdits
{
    internal static int Cap(HeroStats h) => Math.Min(30,h.LevelCap);

    internal static int AttributeTarget(HeroStats h,int[] delta,int index,long desired,bool respec)
    {
        var d=h.Details!;
        int initial=h.Attributes[index];
        long available=initial+(long)h.Points-delta.Where((_,i)=>i!=index).Sum(x=>(long)x);
        long max=Math.Min(available,d.Maximum>0 ? d.Maximum : int.MaxValue);
        int min=respec && d.Minimum>=0 && d.Maximum>d.Minimum ? d.Minimum : initial;
        return max<min ? initial+delta[index] : (int)Math.Clamp(desired,min,max);
    }

    internal static long[] Curve(int cap,Func<int,long> required)
    {
        if (cap is < 1 or > 1000) return Array.Empty<long>();
        var totals=new long[cap];
        for (int level=1;level<cap;level++)
        {
            long step=required(level);
            if (step<=0 || step>long.MaxValue-totals[level-1]) return Array.Empty<long>();
            totals[level]=totals[level-1]+step;
        }
        return totals;
    }

    internal static long? Total(HeroStats h)
    {
        if (h.Details is not { } d || d.Curve.Length!=h.LevelCap || h.Level<1 ||
            h.Level>h.LevelCap || h.Experience<0) return null;
        long start=d.Curve[h.Level-1];
        if (h.Level==h.LevelCap)
            return h.Threshold==0 && h.Experience<=long.MaxValue-start ? start+h.Experience : null;
        if (h.Threshold!=d.Curve[h.Level]-start || h.Experience>=h.Threshold) return null;
        return start+h.Experience;
    }

    // A capped hero can have residual XP. It can be removed, never increased.
    internal static long MaxTarget(HeroStats h,long total) => h.Level==Cap(h) ? total : h.Details!.Curve[Cap(h)-1];

    internal static HeroProgress? Preview(HeroStats h,long target)
    {
        if (Total(h) is not { } total || h.Details is not { } d ||
            target<0 || target>MaxTarget(h,total)) return null;
        int index=Array.BinarySearch(d.Curve,target);
        int level=index>=0 ? index+1 : ~index;
        long free=h.Points+(long)(level-h.Level)*d.PerLevel;
        if (d.PerLevel<0 || h.Points<0 || free>int.MaxValue || free < -int.MaxValue) return null;
        var attributes=h.Attributes;
        if (free<0)
        {
            if (d.Minimum<0 || d.Maximum<=d.Minimum || attributes.Length!=8 ||
                attributes.Any(v=>v<d.Minimum || v>d.Maximum)) return null;
            long spent=attributes.Sum(v=>(long)v-d.Minimum);
            if (spent < -free) return null;
            // Only reclaim the shortfall. Largest remainders keep the split proportional
            // and make rounding deterministic for both the preview and the verified tick.
            var shares=attributes.Select(v=>(v-d.Minimum)*-free).ToArray();
            attributes=attributes.Select((v,i)=>v-(int)(shares[i]/spent)).ToArray();
            int remainder=(int)(-free-shares.Sum(s=>s/spent));
            foreach (int i in Enumerable.Range(0,8).OrderByDescending(i=>shares[i]%spent).Take(remainder))
                attributes[i]--;
            free=0;
        }
        return new(level,target,target-d.Curve[level-1],target-total,(int)free,attributes);
    }

    internal static long? ToLevel(HeroStats h,int level,bool keep)
    {
        if (Total(h)==null || level<1 || level>Cap(h)) return null;
        var curve=h.Details!.Curve;
        if (!keep || level==Cap(h) || h.Level==h.LevelCap) return curve[level-1];
        if (level==h.Level) return Total(h);
        long length=curve[level]-curve[level-1];
        long value=(long)decimal.Floor((decimal)h.Experience/h.Threshold*length);
        return curve[level-1]+Math.Min(value,length-1);
    }

    internal static bool SameProgress(HeroStats before,HeroStats live) => before.SameBudget(live) &&
        before.Experience==live.Experience && before.LevelCap==live.LevelCap && before.Threshold==live.Threshold &&
        before.Details is { } a && live.Details is { } b && a.Minimum==b.Minimum && a.Maximum==b.Maximum &&
        a.PerLevel==b.PerLevel && a.Curve.SequenceEqual(b.Curve);

    // Even a net increase is a local redistribution if any invested point is returned.
    internal static bool IsRedistribution(int[] delta) => delta.Any(x=>x<0);

    internal static bool CanRedistribute(HeroStats h,int[] delta) => CanRedistribute(h,delta,out _);

    internal static bool CanRedistribute(HeroStats h,int[] delta,out int remaining)
    {
        remaining=0;
        if (h.Details is not { } d || d.Minimum<0 || d.Maximum<=d.Minimum || h.Points<0 ||
            h.Attributes.Length!=L.AttributeCount || delta.Length!=L.AttributeCount || !IsRedistribution(delta)) return false;
        long free=h.Points;
        for (int i=0;i<delta.Length;i++)
        {
            if (h.Attributes[i]<d.Minimum || h.Attributes[i]>d.Maximum) return false;
            long value=(long)h.Attributes[i]+delta[i];
            if (value<d.Minimum || value>d.Maximum) return false;
            free-=delta[i];
        }
        if (free is <0 or >int.MaxValue) return false;
        remaining=(int)free;
        return true;
    }

    internal static bool Matches(HeroStats h,int[] delta,int[] actual,int points) =>
        delta.Length==h.Attributes.Length && actual.Length==delta.Length &&
        points>=0 && h.Points-delta.Sum(x=>(long)x)==points &&
        actual.Select((x,i)=>x==(long)h.Attributes[i]+delta[i]).All(ok=>ok);

    internal static bool CanRestore(HeroStats h,bool focus) => h.Details is { Alive:true, Pools.Length:3 } d &&
        d.Pools[0].Current>0 && d.Pools.Take(focus?3:2).All(p=>p.Current>=0 && p.Max>0) &&
        d.Pools.Take(focus?3:2).Any(p=>p.Current<p.Max);
}
