namespace Auction.UserDisplay;

public class ShowBids : IMenuOption
{
	public string Label => "Show bids for this auction";

	public void Execute()
	{
		if (GlobalAuction.Auction is null)
			return;

		BidMenu b = new();
		b.Show();

	}
}