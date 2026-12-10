namespace Auction.UserDisplay;

using Auction.Core;
public class NotificationThread
{
	public static void Start()
	{
		while (true)
		{
			User? activeUser = EnterMenu.ActiveUser;
			if (activeUser is null)
			{
				Thread.Sleep(1000);
				continue;
			}
			int notificationCount = Data.Notifications.GetAllForUser(activeUser.Id).Length;
			Thread.Sleep(2500);

			User? currentUser = EnterMenu.ActiveUser;
			if (currentUser is null || currentUser != activeUser)
				continue;

			int countAfter = Data.Notifications.GetAllForUser(activeUser.Id).Length;

			if (notificationCount < countAfter)
			{
				Helper.ReadAndPause("You have a new notification!");
			}
		}
	}
}