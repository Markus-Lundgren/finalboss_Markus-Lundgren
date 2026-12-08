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

			if (EnterMenu.ActiveUser is null)
				return;

			Auctions = Data.Users.GetAllCreatedAuctionsForUser(EnterMenu.ActiveUser.Id, false);

			if (Auctions.Length > 0)
			{
				foreach (Auction a in Auctions)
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
				case ConsoleKey.E:
					return;
				default:
					Helper.ReadAndPause("Not an option!");
					break;
			}
		}
	}
}