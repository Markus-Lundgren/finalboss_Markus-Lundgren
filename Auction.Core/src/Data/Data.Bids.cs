using Dapper;
using MySql.Data.MySqlClient;

namespace Auction.Core;

public static partial class Data
{
	public static class Bids
	{
		public static Response CreateBidForAuction(Bid bid)
		{
			using var db = GetDBConnection();
			string query = """
				INSERT INTO Bid(AuctionId, UserId, Amount, BidDate)
				SELECT @AuctionId, @UserId, @Amount, @BidDate
				FROM DUAL
				WHERE @Amount > (
					SELECT IFNULL(MAX(Amount),0)
					FROM Bid b
					WHERE AuctionId = @AuctionId
				)
			""";
			try
			{
				if (db.Execute(query, new { bid.AuctionId, bid.UserId, bid.Amount, bid.BidDate }) < 1)
					return new(1, false, "Bid amount is too low");
			}
			// https://mariadb.com/docs/server/reference/error-codes/mariadb-error-codes-1400-to-1499/e1452
			// Cannot add or update a child row: a foreign key constraint fails
			// If Auction does not exist, cannot add bid
			catch (MySqlException e) when (e.Number == 1452)
			{
				return new(1, false, "Auction does not exist");
			}
			catch (Exception)
			{
				return new(1, false, "Something went wrong");
			}
			return new(0, true, null);
		}
		public static Bid[] GetAllForAuction(int id)
		{
			using var db = GetDBConnection();

			string query = $""" 
				SELECT b.* FROM Bid b
				JOIN Auction a ON b.AuctionId = a.Id
				WHERE b.AuctionId = @Id
			""";

			return [.. db.Query<Bid>(query, new { Id = id })];
		}
		public static Bid[] GetAllForUser(int id)
		{
			using var db = GetDBConnection();

			string query = $""" 
				SELECT b.* FROM Bid b
				JOIN Auction a ON b.AuctionId = a.Id
				WHERE b.UserId = @Id
			""";

			return [.. db.Query<Bid>(query, new { Id = id })];
		}

		public static Bid? GetHighestForAuction(int auctionId)
		{
			using var db = GetDBConnection();
			string query = """
				SELECT b.*
				FROM Bid b
				JOIN Auction a ON b.AuctionId = a.Id
				WHERE b.AuctionId = @Id
				ORDER BY b.BidDate DESC, b.Id DESC
				LIMIT 1
			""";

			return db.QueryFirstOrDefault<Bid>(query, new { Id = auctionId });
		}

		public static void Remove(int auctionId)
		{
			using var db = GetDBConnection();

			string query = "DELETE FROM Bid WHERE AuctionId = @AuctionId";

			db.Execute(query, new { AuctionId = auctionId });
		}

		public static void DeleteUserBidsForAuction(int userId, int auctionId)
		{
			using var db = GetDBConnection();

			string query = "DELETE FROM Bid WHERE UserId = @UserId AND AuctionId = @AuctionId";

			db.Execute(query, new { UserId = userId, AuctionId = auctionId });
		}

	}
}