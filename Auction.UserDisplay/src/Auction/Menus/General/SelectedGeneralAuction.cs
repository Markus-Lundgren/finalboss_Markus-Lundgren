namespace Auction.UserDisplay;

using Auction.Core;

public class SelectedGeneralAuction : IMenu
{
	private readonly Dictionary<string, IMenuOption> _options = new()
	{
		["1"] = new ShowBids(),
		["2"] = new AddToWatchlist()
	};
	public void Show()
	{
		while (true)
		{
			Console.Clear();
			if (GlobalUser.User is null)
				return;
			if (GlobalAuction.Auction is null)
				return;

			GlobalAuction.Auction = Data.Auctions.GetByAuctionId(GlobalAuction.Auction.Id);
			Console.WriteLine($"====Auction: {GlobalAuction.Auction.Id}{(GlobalAuction.Auction.Item is null ? "" : $" | {GlobalAuction.Auction.Item.Name}")}====\n");

			Console.WriteLine(GlobalAuction.Auction.Card());

			foreach (var option in _options)
				Console.WriteLine($"{option.Key}. {option.Value.Label}");

			Console.WriteLine("E. Go back");
			ConsoleKey key = Console.ReadKey(intercept: true).Key;

			switch (key)
			{
				case ConsoleKey.D1:
				case ConsoleKey.NumPad1:
				case ConsoleKey.D2:
				case ConsoleKey.NumPad2:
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