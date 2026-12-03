namespace Auction.UserDisplay;

using Auction.Core;

public class AddAuctionItem : IMenuOption
{
	public string Description => "Add auction item";

	public void Execute()
	{
		AuctionItem item = new()
		{
			Name = Helper.ValidateStringInput("Enter item name: "),
			Description = Helper.ValidateStringInput("Write a description about the item: "),
			MinimumBid = Helper.ValidateDecimalInput("Enter minimum price: ")
		};

		ConsoleKey key;
		do
		{
			Console.Write("Do you want to add an buy out price? (y/n): ");
			key = Console.ReadKey(intercept: true).Key;
		}
		while (key != ConsoleKey.Y && key != ConsoleKey.N);

		if (key == ConsoleKey.Y)
		{
			item.BuyNowPrice = Helper.ValidateDecimalInput("Enter buy out price: ");
		}

		Data.AuctionItems.Create(item);
	}
}