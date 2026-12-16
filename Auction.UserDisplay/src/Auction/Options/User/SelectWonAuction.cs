namespace Auction.UserDisplay;

using Auction.Core;
public class SelectWonAuction : IMenuOption
{
	public string Label => "Select won auction";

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
		while (GlobalAuction.Auction is null
			|| GlobalAuction.Auction.StatusId != 3
			|| GlobalUser.User.Id != Data.Bids.GetHighestForAuction(GlobalAuction.Auction.Id).UserId);

		PaymentMenu menu = new();
		menu.Show();
	}
}