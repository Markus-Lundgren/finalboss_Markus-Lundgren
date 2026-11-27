namespace Auction.Core;

using Dapper;

public static partial class Data
{
	public static class Auctions
	{
		/// <summary>
		/// Get all auctions
		/// </summary>
		/// <returns>Auction array</returns>
		public static Auction[] GetAll()
		{
			using var db = GetDBConnection();
			string query = """
				SELECT a.*, i.* 
				FROM Auction a
				LEFT JOIN AuctionItem i ON i.AuctionId = a.Id
			""";

			return [.. db.Query<Auction, AuctionItem, Auction>(query, (auction, item) =>
			{
				if(item is not null)
					auction.Item = item;
				return auction;
			}, splitOn: "AuctionId")];
		}

		public static Auction? GetByAuctionId(int id)
		{
			using var db = GetDBConnection();
			string query = """
				SELECT a.*, i.* 
				FROM Auction a
				LEFT JOIN AuctionItem i ON i.AuctionId = a.Id
				WHERE a.Id = @Id
			""";

			return db.Query<Auction, AuctionItem, Auction>(query, (auction, item) =>
			{
				if (item is not null)
					auction.Item = item;
				return auction;
			},
			new { Id = id },
			splitOn: "AuctionId").FirstOrDefault();
		}

		public static void Create(int userId, DateTime? endDate)
		{
			using var db = GetDBConnection();
			string query = "INSERT INTO Auction(SellerId, StatusId, CreationDate, LastUpdated, EndTime) VALUES(@UserId, 1, NOW(), NOW(), @EndDate)";
			db.Execute(query, new { UserID = userId, EndDate = endDate });
		}
		public static void Publish(int id)
		{
			using var db = GetDBConnection();
			db.Execute("UPDATE Auction SET StatusId = 2, LastUpdated = @LastUpdated WHERE Id = @Id",
			new { Id = id, LastUpdated = DateTime.Now });
		}
		public static void SetSold(int id)
		{
			using var db = GetDBConnection();
			db.Execute("UPDATE Auction SET StatusId = 3 WHERE Id = @Id", new { Id = id });
		}
	}
}