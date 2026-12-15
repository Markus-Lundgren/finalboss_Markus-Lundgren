namespace Auction.UserDisplay;

public interface IMenuOption
{
	string Label { get; }
	void Execute();
}