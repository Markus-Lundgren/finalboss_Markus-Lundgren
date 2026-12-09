namespace Auction.UserDisplay;

using Auction.Core;

public class RemoveAuction : IMenuOption
{
	public string Description => "Remove auction";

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
		if (SelectUserAuction.Auction.StatusId == 5)
		{
			Helper.ReadAndPause("This auction is already removed!");
			return;
		}
		if (SelectUserAuction.Auction.StatusId == 3)
		{
			Helper.ReadAndPause("This auction is sold!");
			return;
		}
		if (SelectUserAuction.Auction.Item is null)
		{
			Helper.ReadAndPause("No item is added for this auction!");
			return;
		}

		Data.Bids.Remove(SelectUserAuction.Auction.Id);

		Data.Auctions.SetRemoved(SelectUserAuction.Auction.Id);
	}
}