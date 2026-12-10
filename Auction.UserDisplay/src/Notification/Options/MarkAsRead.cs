using Auction.Core;

namespace Auction.UserDisplay;

public class MarkAsRead : IMenuOption
{
	public string Description => "Mark all notifications as read";

	public void Execute()
	{
		if (EnterMenu.ActiveUser is null)
		{
			Helper.ReadAndPause("Something went wrong! No user is signed in");
			return;
		}

		Notification[] notifications = [.. Data.Notifications.GetAllForUser(EnterMenu.ActiveUser.Id).Where(n => !n.IsRead)];
		if (notifications.Length < 1)
		{
			Helper.ReadAndPause("All notifications are already read");
			return;
		}
		foreach (Notification n in notifications)
			Data.Notifications.SetRead(n.Id);
	}
}