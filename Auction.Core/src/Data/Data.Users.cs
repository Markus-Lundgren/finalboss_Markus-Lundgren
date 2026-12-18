namespace Auction.Core;

using Dapper;
using BCrypt.Net;
using MySql.Data.MySqlClient;

public static partial class Data
{
	public static class Users
	{
		/// <summary>
		/// Fetch all Users
		/// </summary>
		/// <returns></returns>
		public static User[] GetAll()
		{
			using var db = GetDBConnection();
			string query = "SELECT * FROM User";
			return [.. db.Query<User>(query)];
		}

		/// <summary>
		/// Fetch specific user by id
		/// </summary>
		/// <param name="id"></param>
		/// <returns></returns>
		public static User? GetById(int id)
		{
			using var db = GetDBConnection();
			string query = "SELECT * FROM User WHERE Id = @Id";
			return db.QueryFirstOrDefault<User>(query, new { Id = id });
		}

		/// <summary>Create a user if there is not already an existing one with the same Username, Email or SSN<br/>
		/// If there exists a conflict don't add.
		/// </summary>
		/// <param name="user"></param>
		/// <returns>Response with message depending on success or failure</returns>
		public static Response Create(User user)
		{
			using var db = GetDBConnection();

			string query = """
				INSERT INTO User(Username, Email, Password, CreatedAt, IsSuspended, IsDeleted, Adress, SSN)
				VALUES(@Username, @Email, @Password, @CreatedAt, FALSE, FALSE, @Adress, @SSN)
				RETURNING Id
			""";

			int id = 0;

			try
			{
				id = db.ExecuteScalar<int>(query,
				new
				{
					user.Username,
					user.Email,
					Password = BCrypt.HashPassword(user.Password),
					CreatedAt = DateTime.Now,
					user.Adress,
					user.SSN
				});
				return new(0, true, id.ToString());
			}
			// https://mariadb.com/docs/server/reference/error-codes/mariadb-error-codes-1000-to-1099/e1062
			// Duplicate entry for key
			// This will check if a user exists, if unique values are tied to deleted users, let them use those values
			// Mostly an error check because when deleting a user all unique values should be set to null
			catch (MySqlException e) when (e.Number == 1062)
			{
				//Two queries in one method...
				string findConflict = "SELECT * FROM User WHERE Username = @Username OR Email = @Email OR SSN = @SSN";
				User[] u = [.. db.Query<User>(findConflict, new { user.Username, user.Email, user.SSN })];
				if (u is null)
					return new(1, false, "Something went wrong when trying to find conflict.");

				if (u.Any(u => u.Username == user.Username && !u.IsDeleted))
					return new(1, false, $"{user.Username} is already used.");
				if (u.Any(u => u.Email == user.Email && !u.IsDeleted))
					return new(1, false, $"{user.Email} is already registered to another account.");
				if (u.Any(u => u.SSN == user.SSN && !u.IsDeleted))
					return new(1, false, $"There is already an account registered for this person.");
				// To satisfy return conditions
				return new(1, false, "A conflicting account already exists");
			}
		}

		/// <summary>
		/// Try login user
		/// </summary>
		/// <param name="email"></param>
		/// <param name="password"></param>
		/// <returns></returns>
		public static Response Login(string email, string password, out User? user)
		{
			using var db = GetDBConnection();
			string query = "SELECT * FROM User WHERE Email = @Email";
			user = db.QueryFirstOrDefault<User>(query, new { Email = email });

			if (user is null || user.IsDeleted || !BCrypt.Verify(password, user.Password))
				return new(1, false, "Email or password is wrong!");

			if (user.IsSuspended)
				return new(1, false, $"{user.Username} | Your account is suspended.");

			return new(0, true, null);
		}
		///<summary>Delete a user (soft). </summary>
		public static Response Delete(User user)
		{
			using var db = GetDBConnection();
			string query =
			"""
				UPDATE User SET
				Username = NULL,
				Email = NULL,
				SSN = NULL,
				IsDeleted = TRUE
				WHERE Id = @Id
			""";

			if (db.Execute(query, new { Id = user.Id }) < 1)
				return new(1, false, "Something went wrong when trying to delete user.");

			return new(0, true, null);
		}
		///<summary>Suspend a user with ID, to be used in admin panel</summary>
		public static Response Suspend(int id)
		{
			using var db = GetDBConnection();
			string query =
			"""
				UPDATE User SET
				IsSuspended = TRUE
				WHERE Id = @Id
			""";

			if (db.Execute(query, new { Id = id }) < 1)
				return new(1, false, "Something went wrong when trying to suspend user.");

			return new(0, true, null);
		}

		/// <summary>
		/// Fetch all auctions a user has created
		/// </summary>
		/// <param name="id"></param>
		/// <param name="published">Optional for filtering published auctions</param>
		/// <returns></returns>
		public static Auction[] GetAllCreatedAuctionsForUser(int id, bool published = true)
		{
			using var db = GetDBConnection();
			string query = $"""
				SELECT a.*, i.*, u.*, c.*
				FROM Auction a
				{(published ? "JOIN" : "LEFT JOIN")} AuctionItem i ON a.Id = i.AuctionId
				JOIN User u ON u.Id = a.SellerId
				{(published ? "JOIN" : "LEFT JOIN")} Category c ON c.Id = i.CategoryId
				WHERE a.SellerId = @SellerId
			""";
			return [.. db.Query<Auction, AuctionItem, User, Category, Auction>(query,
				(auction, item, user, category) =>
				{
					if(item is not null)
					{
						item.Category = category;
						auction.Item = item;
					}
					auction.User = user;
					return auction;
				}
			, new { SellerId = id }, splitOn: "AuctionId,Id,Id")];
		}

		/// <summary>
		/// Fetch all auctions a user has participated in
		/// </summary>
		/// <param name="userId"></param>
		/// <returns>Array of all auctions</returns>
		public static Auction[] GetAllParticipatedAuctions(int userId)
		{
			using var db = GetDBConnection();
			string query = """
				SELECT a.*, i.*, b.* 
				FROM Auction a
				JOIN AuctionItem i ON a.Id = i.AuctionId
				JOIN Bid b ON b.AuctionId = a.Id
				WHERE b.UserId = @UserId
			""";
			var uniqueAuctionDict = new Dictionary<int, Auction>();

			db.Query<Auction, AuctionItem, Bid, Auction>(query,
				(auction, item, bid) =>
				{
					if (!uniqueAuctionDict.TryGetValue(auction.Id, out var currentAuction))
					{
						currentAuction = auction;
						currentAuction.Item = item;
						uniqueAuctionDict.Add(currentAuction.Id, currentAuction);
					}
					return currentAuction;
				}
				, new { UserId = userId },
				splitOn: "AuctionId, Id");

			return [.. uniqueAuctionDict.Values];
		}
	}
}