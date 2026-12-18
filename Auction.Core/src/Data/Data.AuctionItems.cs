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
				return new(1, false, "Could not insert auction item into database");

			UpdateDate(item.AuctionId);
			return new(0, true, null);
		}

		public static Response UpdateDescription(int id, string description)
		{
			using var db = GetDBConnection();
			string query = $"""
				UPDATE AuctionItem 
				SET Description = @Description
				WHERE AuctionId = @Id
			""";
			db.Execute(query, new { Description = description, Id = id });
			UpdateDate(id);
			return new(0, true, null);
		}

		public static Response UpdateName(int id, string name)
		{
			using var db = GetDBConnection();
			string query = $"""
				UPDATE AuctionItem 
				SET Name = @Name
				WHERE AuctionId = @Id
			""";
			db.Execute(query, new { Name = name, Id = id });
			UpdateDate(id);
			return new(0, true, null);
		}
		public static Response UpdateMinimumPrice(int id, decimal price)
		{
			using var db = GetDBConnection();
			string query = $"""
				UPDATE AuctionItem 
				SET MinimumBid = @Price
				WHERE AuctionId = @Id
			""";
			db.Execute(query, new { Price = price, Id = id });
			UpdateDate(id);
			return new(0, true, null);
		}

		static void UpdateDate(int id)
		{
			using var db = GetDBConnection();
			string query = "UPDATE Auction SET LastUpdated = @Update WHERE Id = @Id";
			db.Execute(query, new { Update = DateTime.Now, Id = id });
		}

		public static void Delete(int id)
		{
			using var db = GetDBConnection();

			string query = "DELETE FROM AuctionItem WHERE AuctionId = @Id";

			db.Execute(query, new { Id = id });
		}
	}
}