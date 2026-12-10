namespace Auction.UserDisplay;

using Auction.Core;

public class BidMenu : IMenu
{
	// MENY DÄR MAN KAN KOLLA BUDHISTORIK, OCH LÄGGA BUD
	// SKYDDA MOT ATT BUDA PÅ SINA EGNA AUKTIONER
	private readonly Dictionary<string, IMenuOption> _options = new()
	{
		["1"] = new AddBid()
	};

	public static Bid[] Bids = [];
	public void Show()
	{
		if (EnterMenu.ActiveUser is null)
			return;
		if (SelectAuction.Auction is null)
			return;

		Auction auction = SelectAuction.Auction;

		while (true)
		{
			Console.Clear();
			Console.WriteLine($"====Bid for auction====\n");

			Console.WriteLine(auction.Card());

			Bids = Data.Bids.GetAllForAuction(auction.Id);
			if (Bids.Length == 0)
				Console.WriteLine("No bids added for this auction!");
			else
			{
				foreach (Bid b in Bids.Reverse())
				{
					User? u = Data.Users.GetById(b.UserId);
					if (u is not null)
					{
						Console.WriteLine($"User: {u.Username} | Amount: {b.Amount}kr");
					}
				}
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
					if (SelectAuction.Auction.SellerId == EnterMenu.ActiveUser.Id)
					{
						Helper.ReadAndPause("You can't place a bid on your own auction.");
						break;
					}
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