namespace Auction.UserDisplay;

using Auction.Core;

public class SelectUserAuction : IMenuOption
{
	public string Description => "Select auction";

	public static Auction? Auction { get; set; }

	public void Execute()
	{
		if (EnterMenu.ActiveUser is null)
		{
			Helper.ReadAndPause("No user signed in");
			return;
		}

		int auctionId;
		do
		{
			auctionId = Helper.ValidateIntInput("Enter auction id: ");
		}
		while (!UserAuctionsMenu.Auctions.Any(a => a.Id == auctionId));

		Auction = Data.Auctions.GetByAuctionId(auctionId);

		UserSelectedMenu s = new();
		s.Show();
	}
}