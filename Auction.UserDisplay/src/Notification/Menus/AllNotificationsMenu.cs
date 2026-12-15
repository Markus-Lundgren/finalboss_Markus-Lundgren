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
			if (GlobalUser.User is null)
				return;
			Console.Clear();
			Console.WriteLine("====All Notifications====\n");
			Console.Write($"User: {(GlobalUser.User is not null ? $"{GlobalUser.User.Username}\n" : string.Empty)}");

			Notification[] notifications = Data.Notifications.GetAllForUser(GlobalUser.User.Id);

			foreach (Notification n in notifications.Reverse())
			{
				Console.WriteLine("---------------------------");
				Console.WriteLine($"{(n.IsRead ? "(R)" : "(U)")} {n.Message}");
				Console.WriteLine("---------------------------");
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
					Helper.ExecuteOption(key.ToString()[^1..], _options);
					break;
				case ConsoleKey.E:
					return;
				default:
					break;
			}
		}
	}
}