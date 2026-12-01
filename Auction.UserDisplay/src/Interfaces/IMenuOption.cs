namespace Auction.UserDisplay;

public interface IMenuOption
{
	string Key { get; }
	string Description { get; }
	void Execute();
}