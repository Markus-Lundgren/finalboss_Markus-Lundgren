namespace Auction.UserDisplay;

using Auction.Core;

public class MainMenu : IMenu
{
	private readonly Dictionary<string, IMenuOption> _options = new()
	{
		["2"] = new NotificationOption(),
		["3"] = new DeleteUser()
	};
	public void Show()
	{
		while (true)
		{
			if (EnterMenu.ActiveUser is null)
				return;
			Console.Clear();
			Console.WriteLine("====Main menu====\n");
			Console.Write($"User: {(EnterMenu.ActiveUser is not null ? $"{EnterMenu.ActiveUser.Username}\n" : string.Empty)}");
			Console.WriteLine("1. Auctions");
			foreach (var option in _options)
			{
				if (option.Key == "2")
					Console.WriteLine($"{option.Key}. {option.Value.Description} {$"({Data.Notifications.GetAllForUser(EnterMenu.ActiveUser.Id).Count(n => n.IsRead == false)})"}");
				else
					Console.WriteLine($"{option.Key}. {option.Value.Description}");
			}
			Console.WriteLine("E. Sign out");
			ConsoleKey key = Console.ReadKey(intercept: true).Key;

			switch (key)
			{
				case ConsoleKey.D1:
				case ConsoleKey.NumPad1:
					AuctionMenu auction = new();
					auction.Show();
					break;

				case ConsoleKey.D2:
				case ConsoleKey.NumPad2:
				case ConsoleKey.D3:
				case ConsoleKey.NumPad3:
					Helper.ExecuteOption(key.ToString()[^1..], _options);
					break;
				case ConsoleKey.E:
					EnterMenu.ActiveUser = null;
					return;
				default:
					break;
			}
		}
	}
}