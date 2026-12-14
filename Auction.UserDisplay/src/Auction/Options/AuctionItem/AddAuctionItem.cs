namespace Auction.UserDisplay;

using Auction.Core;

public class AddAuctionItem : IMenuOption
{
	public string Description => "Add auction item";
	int _auctionId;
	public AddAuctionItem(int id) => _auctionId = id;
	public AddAuctionItem() { }

	public void Execute(int id)
	{
		_auctionId = id;
		Execute();
	}
	public void Execute()
	{
		if (SelectUserAuction.Auction is not null && SelectUserAuction.Auction.Item is not null)
		{
			Helper.ReadAndPause("An item is already added for this auction");
			return;
		}
		AuctionItem item = new()
		{
			Name = Helper.ValidateStringInput("Enter item name: "),
			Description = Helper.ValidateStringInput("Write a description about the item: "),
			AuctionId = _auctionId
		};

		while (true)
		{
			item.MinimumBid = Helper.ValidateDecimalInput("Enter minimum price: ");

			if (item.MinimumBid < 0)
			{
				Console.WriteLine("Can't put a negative amount!");
				continue;
			}
			break;
		}

		Category[] categories = Data.Categories.GetAll();

		if (categories.Length > 0)
		{
			foreach (Category c in categories)
			{
				Console.WriteLine($"{c.Id}. {c.Name} {(c.ParentId is not null ? $"Parent Id: {c.ParentId}" : "")}");
			}
			int categoryId;
			do
			{
				categoryId = Helper.ValidateIntInput("Enter category id: ");
			}
			while (categoryId < 1 || categoryId > categories.Length);

			item.CategoryId = categoryId;
		}
		else
		{
			Helper.ReadAndPause("No categories exists");
		}

		ConsoleKey key;
		do
		{
			Console.Write("Do you want to add a buy out price? (y/n): ");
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