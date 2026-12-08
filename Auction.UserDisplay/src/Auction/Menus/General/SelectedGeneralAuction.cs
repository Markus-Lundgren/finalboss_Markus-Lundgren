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
					_options.TryGetValue("2", out IMenuOption? add);
					if (add is null)
					{
						Console.WriteLine("Something went wrong");
						break;
					}
					if (add is AddAuctionItem addItem)
						addItem.Execute(SelectAuction.Auction.Id);
					break;
				case ConsoleKey.D3:
				case ConsoleKey.NumPad3:
					_options.TryGetValue("3", out IMenuOption? name);
					if (name is null)
					{
						Console.WriteLine("Something went wrong");
						break;
					}

					name.Execute();
					break;
				case ConsoleKey.D4:
				case ConsoleKey.NumPad4:
					_options.TryGetValue("4", out IMenuOption? desc);
					if (desc is null)
					{
						Console.WriteLine("Something went wrong");
						break;
					}

					desc.Execute();
					break;
				case ConsoleKey.D5:
				case ConsoleKey.NumPad5:
					_options.TryGetValue("5", out IMenuOption? minBid);
					if (minBid is null)
					{
						Console.WriteLine("Something went wrong");
						break;
					}

					minBid.Execute();
					break;
				case ConsoleKey.D6:
				case ConsoleKey.NumPad6:
					_options.TryGetValue("6", out IMenuOption? remove);
					if (remove is null)
					{
						Console.WriteLine("Something went wrong");
						break;
					}

					remove.Execute();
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