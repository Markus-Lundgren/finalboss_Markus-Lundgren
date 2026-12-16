namespace Auction.UserDisplay;

using Auction.Core;

public class PaymentMenu : IMenu
{
	private readonly Dictionary<string, IMenuOption> _options = new()
	{
		["1"] = new PayOption()
	};
	public void Show()
	{
		while (true)
		{
			Console.Clear();
			if (GlobalUser.User is null)
				return;
			if (GlobalAuction.Auction is null)
				return;

			GlobalAuction.Auction = Data.Auctions.GetByAuctionId(GlobalAuction.Auction.Id);
			Console.WriteLine($"====Auction: {GlobalAuction.Auction.Id}{(GlobalAuction.Auction.Item is null ? "" : $" | {GlobalAuction.Auction.Item.Name}")}====\n");

			Console.WriteLine(GlobalAuction.Auction.Card());
			Console.WriteLine($"{(Data.Payments.GetByAuctionId(GlobalAuction.Auction.Id) is not null ?
				"Has paid: "
				: "Amount to pay: ")}{Data.Bids.GetHighestForAuction(GlobalAuction.Auction.Id).Amount}kr\n");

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
					GlobalAuction.Auction = null;
					return;
				default:
					Helper.ReadAndPause("Not an option!");
					break;
			}
		}
	}
}