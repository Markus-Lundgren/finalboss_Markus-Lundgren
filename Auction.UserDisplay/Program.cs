namespace Auction.UserDisplay;

using Auction.Core;
class Program
{
	static void Main(string[] args)
	{
		EnterMenu entry = new();
		Thread firstThread = new Thread(entry.Show);
		Thread updateThread = new Thread(UpdateAuctions.Start);

		updateThread.Start();
		firstThread.Start();
	}
}
