namespace Auction.UserDisplay;

using Auction.Core;

public class UserWatchlistMenu : IMenu
{
	private readonly Dictionary<string, IMenuOption> _options = new()
	{
		["1"] = new SelectAuction(),
		["2"] = new RemoveFromWatchlist()
	};
	public void Show()
	{
		while (true)
		{
			if (GlobalUser.User is null)
				return;

			Console.Clear();
			Console.WriteLine("====Your watchlist====\n");


			Auction[] auctions = [.. Data.AuctionWatchList.GetAllForUser(GlobalUser.User.Id)];

			if (auctions.Length > 0)
			{
				Console.WriteLine($"{"Id",-3} | {"Item",-25} | {"Seller",-20}");
				Console.WriteLine("----+---------------------------+---------------");
				foreach (Auction a in auctions)
				{
					Console.WriteLine($"{a.Id,-3} | {$"{(a.Item is not null ? a.Item.Name : "Deleted auction")}{(a.StatusId != 2 ? $" ({((Status)a.StatusId).ToString()[0]})" : "")}",-25} | {a.User!.Username,-20}");
				}
			}
			else
			{
				Console.WriteLine("Your watchlist is empty!");
			}

			foreach (var option in _options)
			{
				Console.WriteLine($"{option.Key}. {option.Value.Label}");
			}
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
					return;
				default:
					Helper.ReadAndPause("Not an option!");
					break;
			}
		}
	}
}