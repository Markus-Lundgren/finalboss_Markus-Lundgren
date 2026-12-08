namespace Auction.UserDisplay;

using Auction.Core;

public class Publish : IMenuOption
{
	public string Description => "Publish auction";

	public void Execute()
	{
		if (EnterMenu.ActiveUser is null)
		{
			Helper.ReadAndPause("Something went wrong! No user is signed in");
			return;
		}
		if (SelectUserAuction.Auction is null)
		{
			Helper.ReadAndPause("Something went wrong! No auction is selected");
			return;
		}
		if (SelectUserAuction.Auction.StatusId == 2)
		{
			Helper.ReadAndPause("This auction is already published!");
			return;
		}
		Data.Auctions.Publish(SelectUserAuction.Auction.Id);
	}
}