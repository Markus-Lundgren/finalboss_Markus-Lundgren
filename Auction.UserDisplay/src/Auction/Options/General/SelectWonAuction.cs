namespace Auction.UserDisplay;

using Auction.Core;
public class SelectWonAuction : IMenuOption
{
	public string Label => "Select won auction";

	public static Auction? Auction { get; set; }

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
			Auction = Data.Auctions.GetByAuctionId(auctionId);
		}
		while (Auction is null || Auction.StatusId != 3);

		// Later route to new payment menu
		SelectedGeneralAuction s = new();
		s.Show();
	}
}