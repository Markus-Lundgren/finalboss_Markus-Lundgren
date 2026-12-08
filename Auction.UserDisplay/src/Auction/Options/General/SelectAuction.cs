namespace Auction.UserDisplay;

using Auction.Core;

// Select auction for bidding
public class SelectAuction : IMenuOption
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
			Auction = Data.Auctions.GetByAuctionId(auctionId);
		}
		while (Auction is null && Auction.StatusId != 2);

		SelectedGeneralAuction s = new();
		s.Show();
	}
}