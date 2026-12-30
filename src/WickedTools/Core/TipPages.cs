namespace WickedTools.Core;

internal static class TipPages
{
    internal static List<(int Start,int Count)> Split(IEnumerable<int> heights,int limit)
    {
        var pages=new List<(int,int)>();
        int start=0,count=0,used=0;
        foreach (int h in heights)
        {
            if (count>0 && used+h>limit)
            {
                pages.Add((start,count));
                start+=count;
                count=used=0;
            }
            used+=h;
            count++;
        }
        pages.Add((start,count));
        return pages;
    }
}
