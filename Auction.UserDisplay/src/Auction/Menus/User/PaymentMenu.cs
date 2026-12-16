namespace Auction.UserDisplay;

using Auction.Core;

public class PaymentMenu : IMenu
{
	private readonly Dictionary<string, IMenuOption> _options = new()
	{

	};
	public void Show()
	{
		while (true)
		{
			Console.Clear();
			if (GlobalUser.User is null)
				return;
			if (SelectWonAuction.Auction is null)
				return;

			SelectAuction.Auction = Data.Auctions.GetByAuctionId(SelectWonAuction.Auction.Id);
			Console.WriteLine($"====Auction: {SelectWonAuction.Auction.Id}{(SelectWonAuction.Auction.Item is null ? "" : $" | {SelectWonAuction.Auction.Item.Name}")}====\n");

			// I will also display if user has paid already here
			// In the option for payment, already paid for auctions can't have a new payment
			// Note: Auction Id is unique in payment table
			Console.WriteLine(SelectWonAuction.Auction.Card());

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
					SelectAuction.Auction = null;
					return;
				default:
					Helper.ReadAndPause("Not an option!");
					break;
			}
		}
	}
}