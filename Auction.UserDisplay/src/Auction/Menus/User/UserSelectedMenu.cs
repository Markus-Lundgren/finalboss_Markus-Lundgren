namespace Auction.UserDisplay;

using Auction.Core;

public class UserSelectedMenu : IMenu
{

	// Add republish for cancelled or removed auctions 
	// but it will create a new auction with the same item but new id and new publish data
	private readonly Dictionary<string, IMenuOption> _options = new()
	{
		["1"] = new Publish(),
		["2"] = new AddAuctionItem(),
		["3"] = new EditTitle(),
		["4"] = new EditDescription(),
		["5"] = new EditMinimumPrice(),
		["6"] = new RemoveAuction()
	};
	public void Show()
	{
		if (EnterMenu.ActiveUser is null)
			return;
		if (SelectUserAuction.Auction is null)
			return;

		while (true)
		{
			Console.Clear();
			SelectUserAuction.Auction = Data.Auctions.GetByAuctionId(SelectUserAuction.Auction.Id);
			Console.WriteLine($"====Auction: {SelectUserAuction.Auction.Id}{(SelectUserAuction.Auction.Item is null ? "" : $" | {SelectUserAuction.Auction.Item.Name}")}====\n");

			Console.WriteLine(SelectUserAuction.Auction.Card());

			foreach (var option in _options)
			{
				if (SelectUserAuction.Auction.StatusId == 2 && (option.Key == "1" || option.Key == "3"))
					continue;
				if (SelectUserAuction.Auction.Item is not null && option.Key == "2")
					continue;
				Console.WriteLine($"{option.Key}. {option.Value.Description}");
			}
			Console.WriteLine("E. Go back");
			ConsoleKey key = Console.ReadKey(intercept: true).Key;

			switch (key)
			{
				case ConsoleKey.D1:
				case ConsoleKey.NumPad1:
					if (SelectUserAuction.Auction.StatusId == 2)
						break;
					Helper.ExecuteOption(key.ToString()[^1..], _options);
					break;
				case ConsoleKey.D2:
				case ConsoleKey.NumPad2:
					if (SelectUserAuction.Auction.Item is not null)
						break;
					_options.TryGetValue("2", out IMenuOption? add);
					if (add is null)
					{
						Console.WriteLine("Something went wrong");
						break;
					}
					if (add is AddAuctionItem addItem)
						addItem.Execute(SelectUserAuction.Auction.Id);
					break;
				case ConsoleKey.D3:
				case ConsoleKey.NumPad3:
					if (SelectUserAuction.Auction.StatusId == 2)
						break;
					Helper.ExecuteOption(key.ToString()[^1..], _options);
					break;
				case ConsoleKey.D4:
				case ConsoleKey.NumPad4:
					Helper.ExecuteOption(key.ToString()[^1..], _options);
					break;
				case ConsoleKey.D5:
				case ConsoleKey.NumPad5:
					Helper.ExecuteOption(key.ToString()[^1..], _options);
					break;
				case ConsoleKey.D6:
				case ConsoleKey.NumPad6:
					Helper.ExecuteOption(key.ToString()[^1..], _options);
					break;
				case ConsoleKey.E:
					SelectUserAuction.Auction = null;
					return;
				default:
					Helper.ReadAndPause("Not an option!");
					break;
			}
		}
	}
}