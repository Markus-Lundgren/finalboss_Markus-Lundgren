namespace Auction.Tests;

using Auction.Core;
using BCrypt.Net;

public class FakeUserAdapter : IUserData
{
	public Dictionary<int, User> Users { get; } = new();
	public List<int> SuspendedIds { get; } = new();

	private int _nextId = 1;

	public User? GetById(int id) => Users.TryGetValue(id, out var u) ? u : null;

	public Response Suspend(int id)
	{
		Users[id].IsSuspended = true;
		return new(0, null);
	}

	public User[] GetAll() => [.. Users.Values];
	public Response Create(User user)
	{
		User[] users = Users.Values.ToArray();
		if (users.Any(u => u.Username == user.Username))
			return new(1, $"{user.Username} is already used.");
		if (users.Any(u => u.Email == user.Email && !u.IsDeleted))
			return new(1, $"{user.Email} is already registered to another account.");
		if (users.Any(u => u.SSN == user.SSN && !u.IsDeleted))
			return new(1, $"There is already an account registered for this person.");

		int id = _nextId++;
		var storedUser = new User
		{
			Id = id,
			Username = user.Username,
			Email = user.Email,
			Password = BCrypt.HashPassword(user.Password),
			CreatedAt = DateTime.Now,
			IsSuspended = false,
			IsDeleted = false,
			Adress = user.Adress,
			SSN = user.SSN
		};

		Users[id] = storedUser;
		return new(0, id.ToString());

	}
	public Response Login(string email, string password, out User? user)
	{
		user = Users.Values.FirstOrDefault(u => u.Email == email);

		if (user is null || user.IsDeleted)
			return new(1, $"No user found with email: {email}");

		if (!BCrypt.Verify(password, user.Password))
			return new(1, $"Wrong password!");

		if (user.IsSuspended)
			return new(1, $"{user.Username} | Your account is suspended.");

		return new(0, null);
	}
	public Response Delete(User user) => throw new NotImplementedException();
	public Auction[] GetAllCreatedAuctionsForUser(int id, bool published = true) => [];
	public Auction[] GetAllParticipatedAuctions(int id) => [];
}