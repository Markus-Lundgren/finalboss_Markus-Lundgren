namespace Auction.UserDisplay;

using Auction.Core;
class Program
{
	static void Main(string[] args)
	{
		EnterMenu entry = new();
		Thread firstThread = new(entry.Show);
		Thread updateThread = new(UpdateAuctions.Start);
		Thread notificationThread = new(NotificationThread.Start);

		updateThread.Start();
		notificationThread.Start();
		firstThread.Start();
	}
}
