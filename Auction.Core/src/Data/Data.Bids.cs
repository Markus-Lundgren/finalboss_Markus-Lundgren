using Dapper;

namespace Auction.Core;

public static partial class Data
{
	public static class Bids
	{
		public static Bid[]? GetAllForAuction(int id)
		{
			using var db = GetDBConnection();

			string query = $""" 
				SELECT b.* FROM Bid b
				JOIN Auction a ON b.AuctionId = a.Id
				WHERE b.AuctionId = @Id
			""";

			return [.. db.Query<Bid>(query, new { Id = id })];
		}

		public static Bid? GetHighestForAuction(int id)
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

			return db.QueryFirstOrDefault<Bid>(query, new { Id = id });
		}
	}
}