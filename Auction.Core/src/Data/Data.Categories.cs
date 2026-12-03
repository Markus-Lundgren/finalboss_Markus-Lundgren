namespace Auction.Core;

using Dapper;

public static partial class Data
{
	public static class Categories
	{
		/// <summary>
		/// Fetch all existing categories
		/// </summary>
		/// <returns>Array with category objects</returns>
		public static Category[] GetAll()
		{
			using var db = GetDBConnection();

			string query = "SELECT * FROM Category";

			return [.. db.Query<Category>(query)];
		}
	}
}