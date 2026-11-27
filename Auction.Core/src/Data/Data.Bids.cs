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
	}
}