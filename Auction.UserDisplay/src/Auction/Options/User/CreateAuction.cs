namespace Auction.UserDisplay;

using Auction.Core;

public class CreateAuction : IMenuOption
{
	public string Description => "Create new auction";

	public void Execute()
	{
		if (EnterMenu.ActiveUser is null)
		{
			Helper.ReadAndPause("No user signed in");
			return;
		}

		int id = Data.Auctions.Create(EnterMenu.ActiveUser.Id);

		ConsoleKey consoleKey;
		do
		{
			Console.Write("Do you want to add an item? (y/n): ");
			consoleKey = Console.ReadKey(intercept: true).Key;
		}
		while (consoleKey != ConsoleKey.Y && consoleKey != ConsoleKey.N);

		if (consoleKey == ConsoleKey.Y)
		{
			AddAuctionItem option = new(id);
			option.Execute();
		}
	}
}