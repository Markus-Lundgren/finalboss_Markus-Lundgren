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
		public static Auction[] GetAll(bool published = true)
		{
			using var db = GetDBConnection();
			string query = $"""
				SELECT a.*, i.*, u.*
				FROM Auction a
				{(published ? "JOIN" : "LEFT JOIN")} AuctionItem i ON i.AuctionId = a.Id
				JOIN User u ON a.SellerId = u.Id
			""";

			return [.. db.Query<Auction, AuctionItem, User, Auction>(query, (auction, item, user) =>
			{
				if(item is not null)
					auction.Item = item;
				auction.User = user;
				return auction;
			}, splitOn: "AuctionId,Id")];
		}

		public static Auction? GetByAuctionId(int id)
		{
			using var db = GetDBConnection();
			string query = """
				SELECT a.*, i.*, u.*
				FROM Auction a
				LEFT JOIN AuctionItem i ON i.AuctionId = a.Id
				JOIN User u ON u.Id = a.SellerId
				WHERE a.Id = @Id
			""";

			return db.Query<Auction, AuctionItem, User, Auction>(query, (auction, item, user) =>
			{
				if (item is not null)
					auction.Item = item;
				auction.User = user;
				return auction;
			},
			new { Id = id },
			splitOn: "AuctionId,Id").FirstOrDefault();
		}

		public static int Create(int userId)
		{
			using var db = GetDBConnection();
			string query = "INSERT INTO Auction(SellerId, StatusId, CreationDate, LastUpdated, EndTime) VALUES(@UserId, 1, NOW(), NOW(), NULL) RETURNING Id";
			return db.ExecuteScalar<int>(query, new { UserID = userId });
		}
		public static void Publish(int id, DateTime endTime)
		{
			using var db = GetDBConnection();
			db.Execute("UPDATE Auction SET StatusId = 2, LastUpdated = @LastUpdated, EndTime = @EndTime WHERE Id = @Id",
			new { Id = id, LastUpdated = DateTime.Now, EndTime = endTime });
		}
		public static void SetSold(int id)
		{
			using var db = GetDBConnection();
			db.Execute("UPDATE Auction SET StatusId = 3 WHERE Id = @Id", new { Id = id });
		}
		public static void SetCancelled(int id)
		{
			using var db = GetDBConnection();
			db.Execute("UPDATE Auction SET StatusId = 4 WHERE Id = @Id", new { Id = id });
		}
		public static void SetRemoved(int id)
		{
			using var db = GetDBConnection();
			db.Execute("UPDATE Auction SET StatusId = 5 WHERE Id = @Id", new { Id = id });
		}
	}
}