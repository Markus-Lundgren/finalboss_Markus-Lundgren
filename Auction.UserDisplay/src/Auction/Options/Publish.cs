namespace Auction.UserDisplay;

using Auction.Core;

public class Publish : IMenuOption
{
	public string Description => "Publish auction";

	public void Execute()
	{
		if (EnterMenu.ActiveUser is null)
		{
			Console.WriteLine("Something went wrong! No user is signed in");
			return;
		}
		if (SelectUserAuction.Auction is null)
		{
			Console.WriteLine("Something went wrong! No auction is selected");
			return;
		}
		Data.Auctions.Publish(SelectUserAuction.Auction.Id);
	}
}