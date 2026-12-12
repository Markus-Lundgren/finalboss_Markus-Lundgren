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
	}
}