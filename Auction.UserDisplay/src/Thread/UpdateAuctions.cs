namespace Auction.UserDisplay;

using Auction.Core;
public class UpdateAuctions
{
	Auction _auction;
	public void Start()
	{
		while (true)
		{
			SelectAuction.Auction = Data.Auctions.GetByAuctionId(SelectAuction.Auction.Id);
			_auction = SelectAuction.Auction;

			if (_auction.EndTime > DateTime.Now)
			{
				Bid[] bids = Data.Bids.GetAllForAuction(_auction.Id);
				if (bids.Length == 0 || Data.Bids.GetHighestForAuction(_auction.Id).Amount < _auction.Item.MinimumBid)
					Data.Auctions.SetRemoved(_auction.Id);
				else
				{
					Data.Auctions.SetSold(_auction.Id);
				}
			}
			Thread.Sleep(5000);
		}
	}
}