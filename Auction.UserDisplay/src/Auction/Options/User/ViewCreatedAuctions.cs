namespace Auction.UserDisplay;

public class ViewCreatedAuctions : IMenuOption
{
	public string Description => "Show your auctions";

	public void Execute()
	{
		if (EnterMenu.ActiveUser is null)
		{
			Helper.ReadAndPause("Something went wrong! No user is signed in");
			return;
		}
		UserAuctionsMenu ca = new();
		ca.Show();
	}
}