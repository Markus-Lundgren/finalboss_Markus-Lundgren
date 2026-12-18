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

		public static Response Add(int auctionId, int userId, string message)
		{
			using var db = GetDBConnection();
			string query = """
				INSERT INTO Notification(AuctionId, UserId, Message, CreationDate, IsRead) 
				VALUES(@AuctionId, @UserId, @Message, @Date, 0)
			""";
			int affectedRows = db.Execute(query, new
			{
				AuctionId = auctionId,
				UserId = userId,
				Message = message,
				Date = DateTime.Now
			});
			if (affectedRows < 1)
				return new(1, false, "Something went wrong when trying to insert a notification!");
			return new(0, true, null);
		}

		public static void SetRead(int id)
		{
			using var db = GetDBConnection();
			string query = "UPDATE Notification SET IsRead = 1 WHERE Id = @Id";
			db.Execute(query, new { Id = id });
		}

		public static void DeleteForUser(int userId)
		{
			using var db = GetDBConnection();
			string query = "DELETE FROM Notification WHERE UserId = @UserId";
			db.Execute(query, new { UserId = userId });
		}
	}
}