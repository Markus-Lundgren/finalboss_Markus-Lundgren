namespace Auction.UserDisplay;

using Auction.Core;

public class RemoveFromWatchlist : IMenuOption
{
	public string Description => "Remove from watchlist";

	public void Execute()
	{
		if (SelectAuction.Auction is null)
			return;
		if (EnterMenu.ActiveUser is null)
			return;

		Data.AuctionWatchList.Remove(SelectAuction.Auction.Id, EnterMenu.ActiveUser.Id);
		return;
	}
}