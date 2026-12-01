namespace Auction.UserDisplay;

using Auction.Core;
class Program
{
	static void Main(string[] args)
	{
		Thread firstThread = new Thread(EnterMenu.Show);

		firstThread.Start();
	}
}
