namespace Auction.UserDisplay;

using Auction.Core;

public class NotificationOption : IMenuOption
{
	public string Label => $"Show notifications ({Data.Notifications.GetAllForUser(GlobalUser.User.Id).Count(n => !n.IsRead)})";

	public void Execute()
	{
		if (GlobalUser.User is null)
		{
			Helper.ReadAndPause("Something went wrong! No user is signed in");
			return;
		}
		NotificationMenu menu = new();
		menu.Show();
	}
}