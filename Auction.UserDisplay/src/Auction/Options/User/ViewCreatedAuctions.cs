namespace Auction.UserDisplay;

public class ViewCreatedAuctions : IMenuOption
{
	public string Label => "Show your auctions";

	public void Execute()
	{
		if (GlobalUser.User is null)
		{
			Helper.ReadAndPause("Something went wrong! No user is signed in");
			return;
		}
		UserAuctionsMenu ca = new();
		ca.Show();
	}
}