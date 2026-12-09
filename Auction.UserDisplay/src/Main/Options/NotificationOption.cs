namespace Auction.UserDisplay;

public class NotificationOption : IMenuOption
{
	public string Description => "Show notifications";

	public void Execute()
	{
		if (EnterMenu.ActiveUser is null)
		{
			Helper.ReadAndPause("Something went wrong! No user is signed in");
			return;
		}
		NotificationMenu menu = new();
		menu.Show();
	}
}