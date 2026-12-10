namespace Auction.UserDisplay;

using Auction.Core;
public class UpdateAuctions
{
	public static void Start()
	{
		while (true)
		{
			Auction[] auctions = Data.Auctions.GetAll();
			foreach (Auction a in auctions)
			{
				if (a.Item is null)
					continue;
				if (a.StatusId != 2)
					continue;
				if (a.EndTime < DateTime.Now)
				{
					Bid[] bids = Data.Bids.GetAllForAuction(a.Id);
					Bid? highest = Data.Bids.GetHighestForAuction(a.Id);
					if (bids.Length == 0 || highest is null || highest.Amount < a.Item.MinimumBid)
						Data.Auctions.SetRemoved(a.Id);
					else
					{
						Data.Auctions.SetSold(a.Id);
					}
				}
			}
			Thread.Sleep(5000);
		}
	}
}