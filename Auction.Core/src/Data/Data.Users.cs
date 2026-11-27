namespace Auction.Core;

using Dapper;
using BCrypt.Net;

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

		public static Response Create(User user)
		{
			using var db = GetDBConnection();

			string query = """
				INSERT INTO User(Username, Email, Password, CreatedAt, IsBarred, IsDeleted, FName, LName, Adress, SSN)
				VALUES(@Username, @Email, @Password, @CreatedAt, False, False, @FName, @LName, @Adress, @SSN)
			""";

			int affectedRows = db.Execute(query,
			new
			{
				user.Username,
				user.Email,
				Password = BCrypt.HashPassword(user.Password),
				CreatedAt = DateTime.Now,
				user.FName,
				user.LName,
				user.Adress,
				user.SSN
			});

			return new(0, null);
		}

		public static (User?, Response) Login(string email, string password)
		{
			using var db = GetDBConnection();
			string query = "SELECT * FROM User WHERE Email = @Email";
			User? user = db.QueryFirstOrDefault<User>(query, new { Email = email });

			if (user is null || user.IsDeleted)
				return (null, new(1, $"No user found with email: {email}"));

			if (BCrypt.Verify(password, user.Password))
				return (null, new(1, $"Wrong password!"));

			if (user.IsBarred)
				return (null, new(1, $"{user.Username} | Your account is suspended"));

			return (user, new(0, null));
		}
	}
}