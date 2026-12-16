namespace Auction.UserDisplay;

using Auction.Core;

public class UserAuctionsMenu : IMenu
{
	private readonly Dictionary<string, IMenuOption> _options = new()
	{
		["1"] = new SelectUserAuction()
	};

	public static Auction[] Auctions;
	public void Show()
	{

		while (true)
		{
			Console.Clear();
			Console.WriteLine("====Your auctions====\n");

			if (GlobalUser.User is null)
				return;

			Auctions = Data.Users.GetAllCreatedAuctionsForUser(GlobalUser.User.Id, false);

			if (Auctions.Length > 0)
			{
				Console.WriteLine($"{"Id",-3} | {"Item",-25}");
				Console.WriteLine("----+--------------------------");
				foreach (Auction a in Auctions)
				{
					Console.WriteLine($"{a.Id,-3} | {(a.Item is not null ? $"{a.Item.Name} ({((Status)a.StatusId).ToString()[0]})" : "No item added"),-25}");
					Console.WriteLine("----+--------------------------");
				}
			}
			else
				Helper.ReadAndPause("You have not made any auctions!");

			foreach (var option in _options)
				Console.WriteLine($"{option.Key}. {option.Value.Label}");

			Console.WriteLine("E. Go back");
			ConsoleKey key = Console.ReadKey(intercept: true).Key;

			switch (key)
			{
				case ConsoleKey.D1:
				case ConsoleKey.NumPad1:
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