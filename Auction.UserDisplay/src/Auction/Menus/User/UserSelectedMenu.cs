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
		if (GlobalUser.User is null)
			return;
		if (GlobalAuction.Auction is null)
			return;

		while (true)
		{
			Console.Clear();
			GlobalAuction.Auction = Data.Auctions.GetByAuctionId(GlobalAuction.Auction.Id);
			Console.WriteLine($"====Auction: {GlobalAuction.Auction.Id}{(GlobalAuction.Auction.Item is null ? "" : $" | {GlobalAuction.Auction.Item.Name}")}====\n");

			Console.WriteLine(GlobalAuction.Auction.Card());

			foreach (var option in _options)
			{
				if (GlobalAuction.Auction.StatusId == 2 && (option.Key == "1" || option.Key == "3"))
					continue;
				if (GlobalAuction.Auction.Item is not null && option.Key == "2")
					continue;
				if (GlobalAuction.Auction.StatusId == 3)
					continue;
				Console.WriteLine($"{option.Key}. {option.Value.Label}");
			}

			Console.WriteLine("E. Go back");
			ConsoleKey key = Console.ReadKey(intercept: true).Key;

			if (GlobalAuction.Auction.StatusId == 3 && key != ConsoleKey.E)
				key = ConsoleKey.Z;

			switch (key)
			{
				case ConsoleKey.D1:
				case ConsoleKey.NumPad1:
					if (GlobalAuction.Auction.StatusId == 2 || GlobalAuction.Auction.StatusId == 3)
						break;
					Helper.ExecuteOption(key.ToString()[^1..], _options);
					break;
				case ConsoleKey.D2:
				case ConsoleKey.NumPad2:
					if (GlobalAuction.Auction.Item is not null)
						break;
					_options.TryGetValue("2", out IMenuOption? add);
					if (add is null)
					{
						Console.WriteLine("Something went wrong");
						break;
					}
					if (add is AddAuctionItem addItem)
						addItem.Execute(GlobalAuction.Auction.Id);
					break;
				case ConsoleKey.D3:
				case ConsoleKey.NumPad3:
					if (GlobalAuction.Auction.StatusId == 2 || GlobalAuction.Auction.StatusId == 3)
						break;
					Helper.ExecuteOption(key.ToString()[^1..], _options);
					break;
				case ConsoleKey.D4:
				case ConsoleKey.NumPad4:
				case ConsoleKey.D5:
				case ConsoleKey.NumPad5:
				case ConsoleKey.D6:
				case ConsoleKey.NumPad6:
					Helper.ExecuteOption(key.ToString()[^1..], _options);
					break;
				case ConsoleKey.E:
					GlobalAuction.Auction = null;
					return;
				default:
					Helper.ReadAndPause("Not an option!");
					break;
			}
		}
	}
}