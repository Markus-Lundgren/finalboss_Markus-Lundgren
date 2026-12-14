namespace Auction.UserDisplay;

using Auction.Core;
public class NotificationThread
{
	static int _lastNotCount = -1;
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

			int currentNot = Data.Notifications.GetAllForUser(activeUser.Id).Length;

			if (_lastNotCount == -1)
				_lastNotCount = currentNot;

			if (_lastNotCount < currentNot)
			{
				Helper.ReadAndPause("You have a new notification!");
			}
			_lastNotCount = currentNot;
			Thread.Sleep(2500);
		}
	}
}