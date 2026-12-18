namespace Auction.UserDisplay;

using Auction.Core;

public class AddToWatchlist : IMenuOption
{
	public string Label => "Add to watchlist";

	public void Execute()
	{
		if (GlobalAuction.Auction is null)
			return;
		if (GlobalUser.User is null)
			return;

		if (GlobalAuction.Auction.SellerId == GlobalUser.User.Id)
		{
			Helper.ReadAndPause("Can't add your own auction to your watchlist");
			return;
		}

		Response r = Data.AuctionWatchList.Add(GlobalAuction.Auction.Id, GlobalUser.User.Id);
		if (!r.HasSucceeded)
			Helper.ReadAndPause(r.Message);
		return;
	}
}