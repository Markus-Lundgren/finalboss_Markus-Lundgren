namespace Auction.UserDisplay;

using Auction.Core;

public class AddToWatchlist : IMenuOption
{
	public string Description => "Add to watchlist";

	public void Execute()
	{
		if (SelectAuction.Auction is null)
			return;
		if (EnterMenu.ActiveUser is null)
			return;

		if (SelectAuction.Auction.SellerId == EnterMenu.ActiveUser.Id)
		{
			Helper.ReadAndPause("Can't add your own auction to your watchlist");
			return;
		}

		Response r = Data.AuctionWatchList.Add(SelectAuction.Auction.Id, EnterMenu.ActiveUser.Id);
		if (r.Code == 1)
			Helper.ReadAndPause(r.Message);
		return;
	}
}