namespace Auction.UserDisplay;

using Auction.Core;

public class WonAuctionsMenu : IMenu
{
	private readonly Dictionary<string, IMenuOption> _options = new()
	{
		["1"] = new SelectWonAuction()
	};

	private List<Auction> _auctions = [];
	public void Show()
	{

		while (true)
		{
			Console.Clear();
			_auctions.Clear();

			Console.WriteLine("====Your won auctions====\n");

			if (GlobalUser.User is null)
				return;

			foreach (Auction a in Data.Users.GetAllParticipatedAuctions(GlobalUser.User.Id).Where(a => a.StatusId == 3))
			{
				if (Data.Bids.GetHighestForAuction(a.Id).UserId == GlobalUser.User.Id)
					_auctions.Add(a);
			}

			if (_auctions.Count > 0)
			{
				Console.WriteLine($"{"Id",-3} | {"Item",-25}");
				Console.WriteLine("----+--------------------------");
				foreach (Auction a in _auctions)
				{
					Console.WriteLine($"{a.Id,-3} | {$"{a.Item.Name} ({(Data.Payments.GetByAuctionId(a.Id) is not null ? "P" : "U")})",-25}");
					Console.WriteLine("----+--------------------------");
				}
			}
			else
				Helper.ReadAndPause("You have not won any auctions!");

			foreach (var option in _options)
				Console.WriteLine($"{option.Key}. {option.Value.Label}");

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
					Helper.ReadAndPause("Not an option!");
					break;
			}
		}
	}
}