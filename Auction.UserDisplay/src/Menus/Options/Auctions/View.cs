namespace Auction.UserDisplay;

using Auction.Core;

public class View : IMenuOption
{
	public string Description => "Show active auctions";

	public User? ActiveUser;

	public void Execute()
	{
		if (ActiveUser is null)
		{
			Console.WriteLine("Somehting went wrong! No user is signed in");
			return;
		}
	}
}