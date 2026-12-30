using WickedTools.Core;

internal static class AlignmentChecks
{
    internal static void Run(Action<bool,string> check)
    {
        CheckLayoutReuse(check);
        // Visible edges from the supplied 3840x2160 screen crops. Pixel ranges
        // are inclusive, whereas the glyph quads use outer pixel boundaries.
        void Sample(string name,int x,int y,int w,int h,int l,int t,int r,int b,int oldLift)
        {
            var bounds=new InkBounds();
            bounds.AddQuad(l-x,-(t-y+oldLift),r+1-x,-(b+1-y+oldLift));
            bounds.AddQuad(0,0,0,0);
            var offset=bounds.Offset(w,h,1)!.Value;
            double cx=(l+r+1)*.5+offset.X;
            double cy=(t+b+1)*.5+oldLift-offset.Y;
            check(Math.Abs(cx-(x+w*.5))<=.5 && Math.Abs(cy-(y+h*.5))<=.5,name+" physical centre");
            check(Math.Abs(offset.Y-oldLift-7.5)<=.5,name+" measured correction");
        }
        // Before this fix the close label alone was raised by one logical unit.
        Sample("Close",26,22,70,65,53,54,67,69,2);
        Sample("Add to inventory",6,9,517,86,131,47,396,71,0);

        var blank=new InkBounds();
        blank.AddQuad(0,0,0,0);
        blank.AddQuad(0,0,0,-17);
        blank.AddQuad(float.NaN,0,13,-10);
        check(blank.Offset(40,40,1)==null,"No ink for spaces or invalid quads");
        foreach (float unit in new[]{.5f,1f,1.75f,2f})
        foreach (var (width,height) in new[]{(1280,720),(1920,1080),(2560,1440),(3840,2160)})
        foreach (int scale in new[]{70,85,100})
        {
            float factor=Editing.Scale(width,height,scale);
            int w=(int)MathF.Round(295*factor),h=(int)MathF.Round(49*factor);
            var ink=new InkBounds();
            ink.AddQuad(w*.23f*unit,-h*.14f*unit,w*.66f*unit,-h*.39f*unit);
            ink.AddQuad(w*.83f*unit,-h*.72f*unit,w*.33f*unit,-h*.44f*unit);
            ink.AddQuad(0,0,0,0);
            var result=ink.Offset(w,h,unit)!.Value;
            check(Math.Abs(result.X+w*.03f)<=.501 && Math.Abs(result.Y+h*.07f)<=.501,"Multiline block centre");
            check(ink.Offset(w,h,unit)==result,"No accumulated drift");
        }
    }

    private static void CheckLayoutReuse(Action<bool,string> check)
    {
        var visible = new HashSet<object>();
        var retired = new HashSet<object>();
        int created = 0;
        var pool = new LayoutPool<object>(4, () =>
        {
            created++;
            return new object();
        }, (view, enabled) =>
        {
            check(!retired.Contains(view),"Retired graphic must never be reused");
            if (enabled) check(visible.Add(view),"Activate a new or hidden graphic once");
            else check(visible.Remove(view),"Hide only a previously visible graphic");
        }, view =>
        {
            check(!visible.Contains(view) && retired.Add(view),"Only retire hidden graphics once");
        });
        void Commit()
        {
            pool.HideUnused();
            pool.End();
        }
        var keys = new PixelRect(25,-251,475,66);
        var toggle = new PixelRect(706,-226,272,46);
        var footer = new PixelRect(24,-811,145,32);
        var binding = pool.Take(keys);
        var version = pool.Take(footer);
        check(visible.Count==0,"Inactive until layout and draw order are complete");
        Commit();
        var button = pool.Take(toggle);
        var mark = pool.Take(toggle);
        check(button != binding && mark != button, "Separate page rectangles and overlapping graphics");
        check(pool.Take(footer) == version, "Footer stays in place after inserting a control");
        Commit();
        check(visible.SetEquals(new[]{button,mark,version}), "Previous page hidden at end of paint");
        check(pool.Take(keys) == binding && !visible.Contains(binding), "Restore cached binding before showing it");
        pool.Take(footer);
        Commit();
        check(visible.SetEquals(new[]{binding,version}), "No controller buttons on key bindings page");
        var bar = new PixelRect(100,-40,1,5);
        var progress = pool.Take(bar);
        check(progress!=button && progress!=mark,"A cache miss cannot move an old graphic");
        pool.Take(footer);
        Commit();
        for (int i = 0; i < 100; i++)
        {
            check(pool.Take(bar with { Width=10+i })==progress,"Resize a bar at a fixed origin");
            check(pool.Take(footer)==version,"Stationary footer");
            Commit();
        }
        check(created==5 && retired.Count==1,"Growing a bar does not churn the cache");
        var prior = new HashSet<object>{binding,button,mark,version,progress};
        for (int i=0;i<100;i++)
        {
            var next=pool.Take(new PixelRect(i,-240,160,36));
            check(prior.Add(next),"Eviction must not transfer a transform to a new origin");
            check(pool.Take(footer)==version,"Footer survives eviction pressure");
            Commit();
            check(created-retired.Count==4,"Bounded cache after each page change");
            check(visible.SetEquals(new[]{next,version}),"Only the latest page remains visible");
        }
        var restored=pool.Take(keys);
        check(restored!=binding,"Evicted key binding gets fresh geometry");
        Commit();
        check(visible.SetEquals(new[]{restored}),"No stale graphics after returning to bindings");
    }
}
