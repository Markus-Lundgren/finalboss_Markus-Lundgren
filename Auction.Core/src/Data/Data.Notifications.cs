namespace Auction.Core;

using Dapper;
public static partial class Data
{
	public static class Notifications
	{
		public static Notification[] GetAllForAuction(int id)
		{
			using var db = GetDBConnection();
			string query = """
				SELECT * FROM Notification WHERE AuctionId = @AuctionId
			""";

			return [.. db.Query<Notification>(query, new { AuctionId = id })];
		}

		public static Notification[] GetAllForUser(int id)
		{
			using var db = GetDBConnection();
			string query = "SELECT * FROM Notification WHERE UserId = @Id";
			return [.. db.Query<Notification>(query, new { Id = id })];
		}
		public static void Add()
		{
			using var db = GetDBConnection();
			// Gör en insert
			// finalisera
			// Splittra på Notifikationstyp
		}
	}
}