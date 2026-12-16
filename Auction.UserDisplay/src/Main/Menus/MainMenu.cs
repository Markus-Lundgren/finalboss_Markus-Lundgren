namespace Auction.UserDisplay;

public class MainMenu : IMenu
{
	private readonly Dictionary<string, IMenuOption> _options = new()
	{
		["2"] = new NotificationOption(),
		["3"] = new WonOption(),
		["4"] = new DeleteUser()
	};
	public void Show()
	{
		while (true)
		{
			if (GlobalUser.User is null)
				return;
			Console.Clear();
			Console.WriteLine("====Main menu====\n");
			Console.Write($"User: {(GlobalUser.User is not null ? $"{GlobalUser.User.Username}\n" : string.Empty)}");
			Console.WriteLine("1. Auctions");
			foreach (var option in _options)
			{
				Console.WriteLine($"{option.Key}. {option.Value.Label}");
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
				case ConsoleKey.D4:
				case ConsoleKey.NumPad4:
					Helper.ExecuteOption(key.ToString()[^1..], _options);
					break;
				case ConsoleKey.E:
					GlobalUser.User = null;
					return;
				default:
					break;
			}
		}
	}
}