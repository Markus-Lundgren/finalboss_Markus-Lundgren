using Auction.Core;

namespace Auction.UserDisplay;

public class ShowAll : IMenuOption
{
	public string Description => "Show all notifications";

	public void Execute()
	{
		if (EnterMenu.ActiveUser is null)
		{
			Helper.ReadAndPause("Something went wrong! No user is signed in");
			return;
		}

		AllNotificationsMenu menu = new();
		menu.Show();
	}
}