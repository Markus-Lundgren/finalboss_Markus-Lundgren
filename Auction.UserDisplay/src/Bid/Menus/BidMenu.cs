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

	public static List<Bid> Bids;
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

			Bids = Data.Bids.GetAllForAuction(auction.Id).ToList();
			if (Bids.Count == 0)
				Console.WriteLine("No bids added for this auction!");
			else
			{
				foreach (Bid b in Bids)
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
					_options.TryGetValue("1", out IMenuOption? view);
					if (view is null)
					{
						Console.WriteLine("Something went wrong");
						break;
					}
					if (SelectAuction.Auction.SellerId == EnterMenu.ActiveUser.Id)
					{
						Helper.ReadAndPause("You can't place a bid on your own auction.");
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