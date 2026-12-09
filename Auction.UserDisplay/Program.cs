namespace Auction.UserDisplay;

using Auction.Core;
class Program
{
	static void Main(string[] args)
	{
		EnterMenu entry = new();
		Thread firstThread = new Thread(entry.Show);
		UpdateAuctions update = new();
		Thread updateThread = new Thread(update.Start);

		updateThread.Start();
		firstThread.Start();
	}
}
