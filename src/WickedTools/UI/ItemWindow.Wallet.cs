using UnityEngine;
using WickedTools.Core;
using WickedTools.Inventory;

namespace WickedTools.UI;

internal sealed partial class ItemWindow
{
    private static Color CoinColor(Coin coin) => coin switch
    {
        Coin.Gold => Rgb(0xe3bf68), Coin.Silver => Rgb(0xc1d2df), _ => Rgb(0xe29a69)
    };

    private void WalletDetails(ItemRow row, Coin coin)
    {
        const int x = 1044, w = 295;
        var balance = _data.Inventory.Balance;
        Label(x,268,w,row.Name,CoinColor(coin),22,52,true,true);
        Label(x,325,w,L.Balance,Muted,15,28,true);
        Label(x,355,w,balance?.Display ?? "—",Ink,19,38,true);
        Fill(x,414,w,1,Border);
        if (StackQueue.Busy) { Label(x,492,w,L.Verifying,Muted); return; }
        if (!Writable || balance is not { } wallet || WalletService.Disabled)
        {
            WarningLabel(x,488,w,WalletService.Disabled ? L.Unconfirmed :
                _data.Target == null ? L.EditSolo : L.WriteUnavailable,Muted,16,70);
            return;
        }

        int limit = wallet.Limit(coin);
        var input = row with { Limit = limit };
        QuantityField(input,454);
        Presets(input,535);
        var plan = SpawnRules.Plan(_grant.Text,limit);
        bool valid = wallet.TryCredit(coin,plan.Count,out var result);
        if (valid)
        {
            Label(x,583,w,L.NewCount,Muted,15,28,true);
            Label(x,613,w,result.Display,Safe,19,38,true);
        }
        else WarningLabel(x,582,w,limit == 0 ? L.BalanceLimit : plan.Error ?? L.WriteUnavailable,Ink,16,74);
        if (Button(x,692,w,46,L.CreditBalance,false,valid,true) && _data.Target is { } owner)
        {
            _focus = Focus.None;
            _undo = null;
            StackQueue.Credit(owner,coin,plan.Count);
        }
    }
}
