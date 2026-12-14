namespace Auction.UserDisplay;

using Auction.Core;

public class NotificationOption : IMenuOption
{
	public string Description => $"Show notifications ({Data.Notifications.GetAllForUser(EnterMenu.ActiveUser.Id).Count(n => !n.IsRead)})";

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