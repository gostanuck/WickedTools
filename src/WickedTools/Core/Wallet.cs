namespace WickedTools.Core;

// Quantum stores one signed integer in the smallest denomination.
internal enum Coin { Bronze = 1, Silver = 100, Gold = 10_000 }

internal readonly record struct Wallet(int Total)
{
    internal static readonly Coin[] Coins = { Coin.Gold, Coin.Silver, Coin.Bronze };

    internal int Count(Coin coin) => coin switch
    {
        Coin.Gold => Total / 10_000,
        Coin.Silver => Total / 100 % 100,
        Coin.Bronze => Total % 100,
        _ => throw new ArgumentOutOfRangeException(nameof(coin))
    };

    internal int Limit(Coin coin) => Total >= 0 && coin is Coin.Gold or Coin.Silver or Coin.Bronze
        ? (int.MaxValue - Total) / (int)coin : 0;

    internal bool TryCredit(Coin coin, int amount, out Wallet result)
    {
        result = this;
        if (amount <= 0 || amount > Limit(coin)) return false;
        result = new Wallet(checked(Total + amount * (int)coin));
        return true;
    }

    internal string Display => string.Format(L.CoinFormat, Count(Coin.Gold), Count(Coin.Silver), Count(Coin.Bronze));

    // Browser keys only. These rows never enter the game's asset index or inventory.
    internal static long Key(Coin coin) => long.MinValue + (int)coin;

    internal static ItemRow[] Catalog(ItemRow[] items)
    {
        if (items.Length == 0) return items;
        var rows = items.Where(row => row.Type != "Money").ToList();
        foreach (var coin in Coins)
        {
            string type = coin + "Coin";
            string aliases = coin switch
            {
                Coin.Gold => "Gold coins Золото Золотые монеты",
                Coin.Silver => "Silver coins Серебро Серебряные монеты",
                _ => "Bronze coins Copper coins Бронза Бронзовые монеты Медь Медные монеты"
            };
            rows.Add(new ItemRow(Key(coin), BrowseLabels.Type(type), "", "Money", type, "—", null)
            {
                Denomination = coin, SearchNames = ItemTitle.SearchKey(aliases)
            });
        }
        return rows.ToArray();
    }
}
