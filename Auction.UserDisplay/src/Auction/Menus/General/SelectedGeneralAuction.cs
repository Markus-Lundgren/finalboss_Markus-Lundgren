namespace Auction.UserDisplay;

using Auction.Core;

public class SelectedGeneralAuction : IMenu
{

	// Add republish for cancelled or removed auctions 
	// but it will create a new auction with the same item but new id and new publish data
	private readonly Dictionary<string, IMenuOption> _options = new()
	{
		["1"] = new ShowBids()
	};
	public void Show()
	{
		if (EnterMenu.ActiveUser is null)
			return;
		if (SelectAuction.Auction is null)
			return;

		while (true)
		{
			Console.Clear();
			SelectAuction.Auction = Data.Auctions.GetByAuctionId(SelectAuction.Auction.Id);
			Console.WriteLine($"====Auction: {SelectAuction.Auction.Id}{(SelectAuction.Auction.Item is null ? "" : $" | {SelectAuction.Auction.Item.Name}")}====\n");

			Console.WriteLine(SelectAuction.Auction.Card());

			foreach (var option in _options)
			{
				Console.WriteLine($"{option.Key}. {option.Value.Description}");
			}
			Console.WriteLine("E. Go back");
			ConsoleKey key = Console.ReadKey(intercept: true).Key;

			switch (key)
			{
				case ConsoleKey.D1:
				case ConsoleKey.NumPad1:
					_options.TryGetValue("1", out IMenuOption? show);
					if (show is null)
					{
						Console.WriteLine("Something went wrong");
						break;
					}

					show.Execute();
					break;
				case ConsoleKey.D2:
				case ConsoleKey.NumPad2:
					break;
				case ConsoleKey.D3:
				case ConsoleKey.NumPad3:
					break;
				case ConsoleKey.D4:
				case ConsoleKey.NumPad4:
					break;
				case ConsoleKey.D5:
				case ConsoleKey.NumPad5:
					break;
				case ConsoleKey.D6:
				case ConsoleKey.NumPad6:
					break;
				case ConsoleKey.E:
					SelectAuction.Auction = null;
					return;
				default:
					Helper.ReadAndPause("Not an option!");
					break;
			}
		}
	}
}