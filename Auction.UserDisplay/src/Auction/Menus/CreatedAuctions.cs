namespace Auction.UserDisplay;

using Auction.Core;

public class CreatedAuctions : IMenu
{
	private readonly Dictionary<string, IMenuOption> _options = new()
	{
		["1"] = new Select()
	};
	public void Show()
	{

		while (true)
		{
			Console.Clear();
			Console.WriteLine("====Your auctions====\n");

			if (EnterMenu.ActiveUser is null)
				return;

			Auction[] auctions = Data.Users.GetAllCreatedAuctionsForUser(EnterMenu.ActiveUser.Id, false);

			if (auctions.Length > 0)
			{
				foreach (Auction a in auctions)
				{
					Console.WriteLine(a.Card());
				}
			}
			else
			{
				Helper.ReadAndPause("You have not created any auctions!");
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
					_options.TryGetValue("2", out IMenuOption? create);
					if (create is null)
					{
						Console.WriteLine("Something went wrong");
						break;
					}
					create.Execute();
					break;

				case ConsoleKey.D3:
				case ConsoleKey.NumPad3:
					_options.TryGetValue("3", out IMenuOption? userAuctions);
					if (userAuctions is null)
					{
						Console.WriteLine("Something went wrong");
						break;
					}
					userAuctions.Execute();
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