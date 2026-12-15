namespace Auction.UserDisplay;

using Auction.Core;

public class DeleteUser : IMenuOption
{
	public string Label => "Delete account";

	public void Execute()
	{
		if (GlobalUser.User is null)
		{
			Helper.ReadAndPause("Something went wrong! No user is signed in");
			return;
		}

		ConsoleKey consoleKey;
		do
		{
			Console.Write("Are you sure you want to delete your account? (y/n)");
			consoleKey = Console.ReadKey(intercept: true).Key;
		}
		while (consoleKey != ConsoleKey.Y && consoleKey != ConsoleKey.N);

		if (consoleKey == ConsoleKey.N)
			return;

		string email = Helper.ValidateStringInput("Enter email to confirm: ");
		if (!email.Equals(GlobalUser.User.Email, StringComparison.CurrentCultureIgnoreCase))
			return;

		// RENSA DATA

		Bid[] bids = Data.Bids.GetAllForUser(GlobalUser.User.Id);
		foreach (Bid b in bids)
		{
			Auction? a = Data.Auctions.GetByAuctionId(b.AuctionId);
			if (a is null)
				continue;
			if (a.StatusId == 2)
				Data.Bids.DeleteUserBidsForAuction(GlobalUser.User.Id, a.Id);
		}

		Auction[] auctions = Data.AuctionWatchList.GetAllForUser(GlobalUser.User.Id);
		foreach (Auction a in auctions)
		{
			Data.AuctionWatchList.Remove(a.Id, GlobalUser.User.Id);
		}

		Auction[] createdAuctions = Data.Users.GetAllCreatedAuctionsForUser(GlobalUser.User.Id);
		foreach (Auction a in createdAuctions)
		{
			if (a.StatusId == 3)
				continue;
			Data.Auctions.Delete(a.Id);
		}

		Data.Notifications.DeleteForUser(GlobalUser.User.Id);

		Data.Users.Delete(GlobalUser.User);
		GlobalUser.User = null;

		Helper.ReadAndPause("Your account has been deleted.");
	}
}