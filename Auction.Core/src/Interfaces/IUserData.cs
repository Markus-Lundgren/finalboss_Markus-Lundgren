namespace Auction.Core;

public interface IUserData
{
	User[] GetAll();
	User? GetById(int id);
	Response Create(User user);
	Response Login(string email, string password, out User? user);
	Response Delete(User user);
	Response Suspend(int id);
	Auction[] GetAllCreatedAuctionsForUser(int id, bool published = true);
	Auction[] GetAllParticipatedAuctions(int id);
}