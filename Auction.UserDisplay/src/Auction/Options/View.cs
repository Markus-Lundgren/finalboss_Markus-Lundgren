namespace Auction.UserDisplay;

using Auction.Core;

public class View : IMenuOption
{
	public string Description => "Show active auctions";

	public void Execute()
	{
		if (EnterMenu.ActiveUser is null)
		{
			Helper.ReadAndPause("Something went wrong! No user is signed in");
			return;
		}
		ViewAuction v = new();
		v.Show();
	}
}