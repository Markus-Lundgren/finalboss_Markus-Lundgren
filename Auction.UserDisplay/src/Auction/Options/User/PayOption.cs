namespace Auction.UserDisplay;

using Auction.Core;

public class PayOption : IMenuOption
{
	public string Label => "Pay";

	public void Execute()
	{
		if (GlobalAuction.Auction is null)
			return;

		if (Data.Payments.GetByAuctionId(GlobalAuction.Auction.Id) is not null)
		{
			Helper.ReadAndPause("This auction is already paid for");
			return;
		}

		// Quick and easy solution
		// Assumes full payment
		// Assumes one time payment
		Data.Payments.Add(GlobalAuction.Auction.Id, GlobalUser.User.Id, Data.Bids.GetHighestForAuction(GlobalAuction.Auction.Id).Amount);
	}
}