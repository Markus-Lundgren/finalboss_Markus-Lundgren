namespace Auction.UserDisplay;

public interface IMenuOption
{
	string Description { get; }
	void Execute();
}