namespace Auction.UserDisplay;

using Auction.Core;

public class GetWatchlist : IMenuOption
{
	public string Description => "Show watchlist";

	public void Execute()
	{
		UserWatchlistMenu menu = new();
		menu.Show();
	}
}