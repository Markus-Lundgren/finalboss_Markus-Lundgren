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

		Auction? auction = SelectUserAuction.Auction;

		if (auction is null)
		{
			Helper.ReadAndPause("Something went wrong! No auction is selected");
			return;
		}

		if (auction.StatusId == 5)
		{
			Helper.ReadAndPause("This auction is already removed!");
			return;
		}

		if (auction.StatusId == 3)
		{
			Helper.ReadAndPause("This auction is sold!");
			return;
		}

		// Senare lägg till att detta tar bort den helt ur databasen
		if (auction.Item is null)
		{
			Helper.ReadAndPause("No item is added for this auction!");
			return;
		}

		Data.Bids.Remove(auction.Id);

		Data.Auctions.SetRemoved(auction.Id);

		User[] users = Data.AuctionWatchList.GetAllUsersForAuction(auction.Id);
		if (users.Length == 0)
			return;
		foreach (User u in users)
		{
			Data.Notifications.Add(auction.Id, u.Id, $"Auction: {auction.Item.Name} by {auction.User.Username} has been removed");
		}
	}
}