using Dapper;
using MySql.Data.MySqlClient;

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
		public static Response Add(int auctionId, int userId)
		{
			using var db = GetDBConnection();

			string query = "INSERT INTO AuctionWatchlist(AuctionId, UserId) VALUES(@AuctionId, @UserId)";

			try
			{
				db.Execute(query, new { AuctionId = auctionId, UserId = userId });
				return new(0, true, null);
			}
			// https://mariadb.com/docs/server/reference/error-codes/mariadb-error-codes-1000-to-1099/e1062
			catch (MySqlException e) when (e.Number == 1062)
			{
				return new(1, false, "This auction is already added to your watchlist!");
			}
		}

		public static void Remove(int auctionId, int userId)
		{
			using var db = GetDBConnection();

			string query = "DELETE FROM AuctionWatchlist WHERE AuctionId = @AuctionId AND UserId = @UserId";

			db.Execute(query, new { AuctionId = auctionId, UserId = userId });
		}

		public static Auction[] GetAllForUser(int id)
		{
			using var db = GetDBConnection();

			string query = """
				SELECT a.*, i.*, u.*, c.*
				FROM AuctionWatchlist aw
				JOIN Auction a ON aw.AuctionId = a.Id
				JOIN AuctionItem i ON i.AuctionId = a.Id
				JOIN User u ON a.SellerId = u.Id
				JOIN Category c ON i.CategoryId = c.Id
				WHERE aw.UserId = @Id
			""";

			return [.. db.Query<Auction, AuctionItem, User, Category, Auction>(query,
			(auction, item, user, category) =>
			{
				item.Category = category;
				auction.User = user;
				auction.Item = item;
				return auction;
			}, new {Id = id}, splitOn:"AuctionId,Id,Id")];
		}

		public static User[] GetAllUsersForAuction(int auctionId)
		{
			using var db = GetDBConnection();

			string query = """
				SELECT u.*
				FROM User u
				JOIN AuctionWatchlist aw ON aw.UserId = u.Id
				WHERE aw.AuctionId = @Id
			""";

			return [.. db.Query<User>(query, new { Id = auctionId })];
		}
	}
}