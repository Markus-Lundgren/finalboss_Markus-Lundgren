namespace Auction.UserDisplay;

using Auction.Core;

public class GetWatchlist : IMenuOption
{
	public string Label => "Show watchlist";

	public void Execute()
	{
		UserWatchlistMenu menu = new();
		menu.Show();
	}
}