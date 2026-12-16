namespace Auction.UserDisplay;

using Auction.Core;

public class WonOption : IMenuOption
{
	public string Label => "Show won auctions";

	public void Execute()
	{
		if (GlobalUser.User is null)
		{
			Helper.ReadAndPause("Something went wrong! No user is signed in");
			return;
		}
		WonAuctionsMenu menu = new();
		menu.Show();
	}
}