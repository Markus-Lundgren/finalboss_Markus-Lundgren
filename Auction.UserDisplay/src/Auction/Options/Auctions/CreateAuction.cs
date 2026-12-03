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

		int days;
		do
		{
			Console.Write("Enter days to publish: ");
		}
		while (!int.TryParse(Console.ReadLine(), out days) && days > 0 && days <= 31);
		DateTime endDate = DateTime.Today.AddDays(days);

		int id = Data.Auctions.Create(EnterMenu.ActiveUser.Id, endDate);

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