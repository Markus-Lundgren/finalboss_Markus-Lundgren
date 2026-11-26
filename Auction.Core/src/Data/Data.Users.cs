namespace Auction.Core;

using Dapper;

public static partial class Data
{
	public static class Users
	{
		public static User[] GetAll()
		{
			using var db = GetDBConnection();
			string query = "SELECT * FROM User";
			return [.. db.Query<User>(query)];
		}
	}
}