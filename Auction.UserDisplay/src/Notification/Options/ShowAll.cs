namespace Auction.UserDisplay;

public class ShowAll : IMenuOption
{
	public string Label => "Show all notifications";

	public void Execute()
	{
		if (GlobalUser.User is null)
		{
			Helper.ReadAndPause("Something went wrong! No user is signed in");
			return;
		}

		AllNotificationsMenu menu = new();
		menu.Show();
	}
}