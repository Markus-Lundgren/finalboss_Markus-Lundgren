namespace Auction.Core;

public class UserDataAdapter : IUserData
{
	public User[] GetAll() => Data.Users.GetAll();

	public User? GetById(int id) => Data.Users.GetById(id);

	public Response Create(User user) => Data.Users.Create(user);

	public Response Login(string email, string password, out User? user) =>
		Data.Users.Login(email, password, out user);

	public Response Delete(User user) => Data.Users.Delete(user);

	public Response Suspend(int id) => Data.Users.Suspend(id);

	public Auction[] GetAllCreatedAuctionsForUser(int id, bool published = true) =>
		Data.Users.GetAllCreatedAuctionsForUser(id, published);

	public Auction[] GetAllParticipatedAuctions(int id) =>
		Data.Users.GetAllParticipatedAuctions(id);
}