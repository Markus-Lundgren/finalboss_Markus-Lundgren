namespace Auction.UserDisplay;

using Auction.Core;

public class NotificationMenu : IMenu
{
	private readonly Dictionary<string, IMenuOption> _options = new()
	{
	};
	public void Show()
	{
		while (true)
		{
			if (EnterMenu.ActiveUser is null)
				return;
			Console.Clear();
			Console.WriteLine("====Notifications====\n");
			Console.Write($"User: {(EnterMenu.ActiveUser is not null ? $"{EnterMenu.ActiveUser.Username}\n" : string.Empty)}");

			// Notification get if bidded higher, 
			// get current highest, get has bidded
			// Spara nuvarande bid amount för varje auction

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

					break;
				case ConsoleKey.D2:
				case ConsoleKey.NumPad2:

					break;
				case ConsoleKey.E:
					return;
				default:
					break;
			}
		}
	}
}