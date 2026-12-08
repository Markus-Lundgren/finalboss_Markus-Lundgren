namespace Auction.UserDisplay;

using Auction.Core;
public class ShowBids : IMenuOption
{
	public string Description => "Show bids for this auction";

	public void Execute()
	{
		if (SelectAuction.Auction is null)
			return;

		BidMenu b = new();
		b.Show();

	}
}