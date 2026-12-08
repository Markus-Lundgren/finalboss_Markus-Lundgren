namespace Auction.UserDisplay;

using Auction.Core;

public class BidMenu : IMenu
{
	// MENY DÄR MAN KAN KOLLA BUDHISTORIK, OCH LÄGGA BUD
	// SKYDDA MOT ATT BUDA PÅ SINA EGNA AUKTIONER
	private readonly Dictionary<string, IMenuOption> _options = new()
	{

	};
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

			Bid[] bids = Data.Bids.GetAllForAuction(auction.Id);
			if (bids.Length == 0)
				Console.WriteLine("No bids added for this auction!");
			else
			{
				foreach (Bid b in bids)
				{
					User? u = Data.Users.GetById(b.UserId);
					if (u is not null)
					{
						Console.WriteLine($"User: {u.Username} | Amount: {b.Amount}");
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

					view.Execute();
					break;
				case ConsoleKey.E:
					SelectAuction.Auction = null;
					return;
				default:
					Helper.ReadAndPause("Not an option!");
					break;
			}
		}
	}
}