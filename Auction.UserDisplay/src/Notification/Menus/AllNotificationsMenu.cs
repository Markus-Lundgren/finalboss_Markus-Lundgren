namespace Auction.UserDisplay;

using Auction.Core;

public class AllNotificationsMenu : IMenu
{
	private readonly Dictionary<string, IMenuOption> _options = new()
	{
		["1"] = new MarkAsRead()
	};
	public void Show()
	{
		while (true)
		{
			if (EnterMenu.ActiveUser is null)
				return;
			Console.Clear();
			Console.WriteLine("====All Notifications====\n");
			Console.Write($"User: {(EnterMenu.ActiveUser is not null ? $"{EnterMenu.ActiveUser.Username}\n" : string.Empty)}");

			Notification[] notifications = Data.Notifications.GetAllForUser(EnterMenu.ActiveUser.Id);

			foreach (Notification n in notifications.Reverse())
			{
				Console.WriteLine("---------------------------");
				Console.WriteLine($"{(n.IsRead ? "(R)" : "(U)")} {n.Message}");
				Console.WriteLine("---------------------------");
			}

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
					Helper.ExecuteOption(key.ToString()[^1..], _options);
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