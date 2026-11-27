namespace Auction.Core;

using Dapper;
using MySql.Data.MySqlClient;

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
				auction.Item = item;
				return auction;
			},
			new { Id = id },
			splitOn: "AuctionId").FirstOrDefault();
		}
	}
}