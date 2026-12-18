namespace Auction.Core;

using Dapper;

public static partial class Data
{
	public static class Payments
	{
		public static Payment[] GetAll()
		{
			using var db = GetDBConnection();
			return [.. db.Query<Payment>("SELECT * FROM Payment")];
		}
		public static Payment? GetByAuctionId(int id)
		{
			using var db = GetDBConnection();
			return db.QueryFirstOrDefault<Payment>(
				"SELECT * FROM Payment WHERE AuctionId = @AuctionId",
				new { AuctionId = id });
		}

		public static Payment[] GetAllByUserId(int id)
		{
			using var db = GetDBConnection();
			return [.. db.Query<Payment>(
				"SELECT * FROM Payment WHERE UserId = @UserId",
				new { UserId = id })];
		}

		public static void Add(int auctionId, int userId, decimal amount)
		{
			using var db = GetDBConnection();

			string query = """
				INSERT INTO Payment(AuctionId, UserId, Amount, CreatedAt, PaidAt)
				VALUES(@AuctionId, @UserId, @Amount, @Created, NULL)
			""";

			db.Execute(query, new
			{
				AuctionId = auctionId,
				UserId = userId,
				Amount = amount,
				Created = DateTime.Now
			});
		}

		public static Response PayById(int id)
		{
			using var db = GetDBConnection();
			int affectedRows = db.Execute("UPDATE Payment SET PaidAt = @Paid", new { Paid = DateTime.Now });
			if (affectedRows < 1)
				return new(1, false, "No payment with that id exists");
			return new(0, true, null);
		}
	}
}