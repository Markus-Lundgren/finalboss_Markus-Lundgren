namespace Auction.UserDisplay;

using Auction.Core;

// Select auction for bidding
public class SelectAuction : IMenuOption
{
	public string Label => "Select auction";

	public void Execute()
	{
		if (GlobalUser.User is null)
		{
			Helper.ReadAndPause("No user signed in");
			return;
		}

		int auctionId;
		do
		{
			auctionId = Helper.ValidateIntInput("Enter auction id: ");
			GlobalAuction.Auction = Data.Auctions.GetByAuctionId(auctionId);
		}
		while (GlobalAuction.Auction is null || GlobalAuction.Auction.StatusId != 2);

		SelectedGeneralAuction s = new();
		s.Show();
	}
}