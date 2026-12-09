namespace Auction.UserDisplay;

using Auction.Core;

public class ViewAuction : IMenu
{
	private readonly Dictionary<string, IMenuOption> _options = new()
	{
		["1"] = new SelectAuction()
	};
	public void Show()
	{
		while (true)
		{
			if (EnterMenu.ActiveUser is null)
				return;
			Console.Clear();
			Console.WriteLine($"====All auctions====\n");

			Auction[] auctions = [.. Data.Auctions.GetAll().Where(a => a.StatusId == 2)];

			if (auctions.Length > 0)
			{
				Console.WriteLine($"{"Id",-3} | {"Item",-25} | {"Seller",-20}");
				Console.WriteLine("----+---------------------------+---------------");
				foreach (Auction a in auctions)
				{
					Console.WriteLine($"{a.Id,-3} | {a.Item!.Name,-25} | {$"{(a.User.Username is null ? "Deleted user" : $"{a.User!.Username}")}",-20}");
					Console.WriteLine("----+---------------------------+---------------");
				}
			}
			else
			{
				Helper.ReadAndPause("There are no ongoing auctions!");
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
				case ConsoleKey.E:
					SelectUserAuction.Auction = null;
					return;
				default:
					Helper.ReadAndPause("Not an option!");
					break;
			}
		}
	}
}