namespace Auction.UserDisplay;

public class GetWatchlist : IMenuOption
{
	public string Label => "Show watchlist";

	public void Execute()
	{
		UserWatchlistMenu menu = new();
		menu.Show();
	}
}