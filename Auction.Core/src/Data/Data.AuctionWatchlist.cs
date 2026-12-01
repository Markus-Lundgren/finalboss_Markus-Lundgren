using Dapper;

namespace Auction.Core;

public static partial class Data
{
	public static class AuctionWatchList
	{
		/// <summary>
		/// Add auction to a watchlist
		/// </summary>
		/// <param name="userId"></param>
		/// <param name="auctionId"></param>
		public static void Add(int auctionId, int userId)
		{
			using var db = GetDBConnection();

			string query = "INSERT INTO AuctionWatchlist(AuctionId, UserId) VALUES(@AuctionId, @UserId)";

			db.Execute(query, new { AuctionId = auctionId, UserId = userId });
		}

		public static void Remove(int auctionId, int userId)
		{
			using var db = GetDBConnection();

			string query = "DELETE FROM AuctionWatchlist WHERE AuctionId = @AuctionId AND UserId = @UserId";

			db.Execute(query, new { AuctionId = auctionId, UserId = userId });
		}
	}
}