using Auction.Core;

namespace Auction.UserDisplay;

public class EnterMenu : IMenu
{
	private static readonly Dictionary<string, IMenuOption> _options = new()
	{
		["1"] = new Login(),
		["2"] = new CreateUser()
	};

	public static User? ActiveUser { get; private set; }

	public static void Show()
	{
		while (true)
		{
			Console.Clear();
			Console.WriteLine("====Welcome to Markus Auction====\n");
			Console.Write($"{(ActiveUser is not null ? $"\n{ActiveUser.Username}\n" : string.Empty)}");
			foreach (var option in _options)
			{
				Console.WriteLine($"{option.Key}. {option.Value.Description}");
			}
			Console.WriteLine("E. Exit");

			ConsoleKey key = Console.ReadKey(intercept: true).Key;

			switch (key)
			{
				case ConsoleKey.D1:
				case ConsoleKey.NumPad1:
					_options.TryGetValue("1", out IMenuOption? login);
					if (login is null)
					{
						Console.WriteLine("Something went wrong when trying to sign in");
						Console.ReadKey();
						break;
					}
					login.Execute();
					if (login is Login loginOption && loginOption.ActiveUser is not null)
						ActiveUser = loginOption.ActiveUser;
					break;

				case ConsoleKey.D2:
				case ConsoleKey.NumPad2:
					_options.TryGetValue("2", out IMenuOption? create);
					if (create is null)
					{
						Console.WriteLine("Something went wrong when trying to create a user");
						break;
					}
					create.Execute();
					if (create is CreateUser createUser && createUser.ActiveUser is not null)
						ActiveUser = createUser.ActiveUser;
					break;
				case ConsoleKey.E:
					Environment.Exit(0);
					break;
				default:
					Console.WriteLine("Not an option!");
					break;
			}
		}
	}
}