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

					var uniqueBids = bids.Select(b => b.UserId).Distinct();

					if (bids.Length == 0 || highest is null || highest.Amount < a.Item.MinimumBid)
					{
						Data.Auctions.SetRemoved(a.Id);
						foreach (var uniqueId in uniqueBids)
						{
							Data.Notifications.Add(a.Id, uniqueId, $"{a.Item.Name} is removed");
						}
					}
					else
					{
						Data.Auctions.SetSold(a.Id);
						Data.Notifications.Add(a.Id, highest.UserId, $"You won {a.Item.Name} for {highest.Amount}kr!");
						foreach (var uniqueId in uniqueBids.Where(id => id != highest.UserId))
						{
							Data.Notifications.Add(a.Id, uniqueId, $"{a.Item.Name} has been sold");
						}
					}
				}
			}
			Thread.Sleep(5000);
		}
	}
}