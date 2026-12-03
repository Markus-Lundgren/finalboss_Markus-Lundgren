namespace Auction.UserDisplay;

using Auction.Core;

public class Select : IMenuOption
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
		while (!CreatedAuctions.Auctions.Any(a => a.Id == auctionId));

		Auction = Data.Auctions.GetByAuctionId(auctionId);

		SelectedAuctions s = new();
		s.Show();
	}
}