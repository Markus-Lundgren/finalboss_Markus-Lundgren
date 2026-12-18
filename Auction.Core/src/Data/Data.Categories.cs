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

		/// <summary>
		/// Add a category to the database
		/// </summary>
		/// <param name="name"></param>
		/// <param name="parentId"></param>
		/// <returns></returns>
		public static Response AddCategory(string name, int? parentId)
		{
			using var db = GetDBConnection();
			string query = "INSERT INTO Category(Name, ParentId) VALUES(@Name, @ParentId)";
			if (db.Execute(query, new { Name = name, ParentId = parentId }) < 1)
				return new(1, false, "Something went wrong when trying to insert a new category. Check the database!");
			return new(0, true, null);
		}
	}
}