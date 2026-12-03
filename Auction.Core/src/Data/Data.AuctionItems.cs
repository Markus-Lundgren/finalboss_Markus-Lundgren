using Dapper;

namespace Auction.Core;

public static partial class Data
{
	public static class AuctionItems
	{
		public static Response Create(AuctionItem item)
		{
			using var db = GetDBConnection();
			string query = """
				INSERT INTO AuctionItem(AuctionId, CategoryId, Name, Description, MinimumBid, BuyNowPrice)
				VALUES(@AuctionId, @CategoryId, @Name, @Description, @MinimumBid, @BuyNowPrice)
			""";
			int rows = db.Execute(query, new
			{
				item.AuctionId,
				item.CategoryId,
				item.Name,
				item.Description,
				item.MinimumBid,
				item.BuyNowPrice
			});
			if (rows < 1)
				return new(1, "Could not insert auction item into database");
			return new(0, null);
		}
	}
}