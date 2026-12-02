namespace Auction.UserDisplay;

using Auction.Core;

public class MainMenu : IMenu
{
	private readonly Dictionary<string, IMenuOption> _options = new()
	{
		["1"] = new View()
	};
	public void Show()
	{
		while (true)
		{
			Console.Clear();
			Console.WriteLine("====Main menu====\n");
			Console.Write($"{(EnterMenu.ActiveUser is not null ? $"\n{EnterMenu.ActiveUser.Username}\n" : string.Empty)}");
			foreach (var option in _options)
			{
				Console.WriteLine($"{option.Key}. {option.Value.Description}");
			}
			Console.WriteLine("E. Sign out");
			ConsoleKey key = Console.ReadKey(intercept: true).Key;

			switch (key)
			{
				case ConsoleKey.D1:
				case ConsoleKey.NumPad1:
					_options.TryGetValue("1", out IMenuOption? view);
					if (view is null)
					{
						Console.WriteLine("Something went wrong");
						break;
					}

					view.Execute();
					break;

				case ConsoleKey.D2:
				case ConsoleKey.NumPad2:
					_options.TryGetValue("2", out IMenuOption? option);
					if (option is null)
					{
						Console.WriteLine("Something went wrong");
						break;
					}
					option.Execute();
					break;
				case ConsoleKey.E:
					EnterMenu.ActiveUser = null;
					return;
				default:
					Console.WriteLine("Not an option!");
					break;
			}
		}
	}
}