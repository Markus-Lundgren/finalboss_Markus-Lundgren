namespace Auction.UserDisplay;

using Auction.Core;

public class DeleteUser : IMenuOption
{
	public string Description => "Delete account";

	public void Execute()
	{
		if (EnterMenu.ActiveUser is null)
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
		if (!email.Equals(EnterMenu.ActiveUser.Email, StringComparison.CurrentCultureIgnoreCase))
			return;

		// RENSA DATA

		Bid[] bids = Data.Bids.GetAllForUser(EnterMenu.ActiveUser.Id);
		foreach (Bid b in bids)
		{
			Auction? a = Data.Auctions.GetByAuctionId(b.AuctionId);
			if (a is null)
				continue;
			if (a.StatusId == 2)
				Data.Bids.DeleteUserBidsForAuction(EnterMenu.ActiveUser.Id, a.Id);
		}

		Auction[] auctions = Data.AuctionWatchList.GetAllForUser(EnterMenu.ActiveUser.Id);
		foreach (Auction a in auctions)
		{
			Data.AuctionWatchList.Remove(a.Id, EnterMenu.ActiveUser.Id);
		}

		Auction[] createdAuctions = Data.Users.GetAllCreatedAuctionsForUser(EnterMenu.ActiveUser.Id);
		foreach (Auction a in createdAuctions)
		{
			if (a.StatusId == 3)
				continue;
			Data.Auctions.Delete(a.Id);
		}

		Data.Notifications.DeleteForUser(EnterMenu.ActiveUser.Id);

		Data.Users.Delete(EnterMenu.ActiveUser);
		EnterMenu.ActiveUser = null;

		Helper.ReadAndPause("Your account has been deleted.");
	}
}