namespace Auction.UserDisplay;

using Auction.Core;

public class AddBid : IMenuOption
{
	public string Description => "Place bid";

	public void Execute()
	{
		decimal highestBid = BidMenu.Bids.Length == 0 ? 0 : BidMenu.Bids.Max(b => b.Amount);
		decimal amount;

		if (SelectAuction.Auction is null)
			return;

		if (SelectAuction.Auction.StatusId != 2)
		{
			Helper.ReadAndPause("Can't bid on an auction that is not ongoing!");
			return;
		}

		if (SelectAuction.Auction.EndTime < DateTime.Now)
		{
			Helper.ReadAndPause("Can't place a bid! The auction is closed");
			return;
		}

		if (BidMenu.Bids?.FirstOrDefault(b => b.Amount == highestBid)?.UserId == EnterMenu.ActiveUser!.Id)
		{
			Helper.ReadAndPause("You can't bid twice in a row on the same auction!");
			return;
		}
		while (true)
		{
			amount = Helper.ValidateIntInput("Enter amount: ");
			if (amount < 0)
			{
				Helper.ReadAndPause("Amount must be higher than 0");
				continue;
			}
			if (amount < highestBid + GetMinimumBidincrease(highestBid))
			{
				Helper.ReadAndPause($"Amount must be at least {GetMinimumBidincrease(highestBid)}kr higher than current highest: {highestBid}kr");
				continue;
			}
			break;
		}
		// Store bid list before placing bid, prevent error with multiple bids at smae time
		Bid[] bids = Data.Bids.GetAllForAuction(SelectAuction.Auction.Id);

		Bid bid = new()
		{
			Amount = amount,
			AuctionId = SelectAuction.Auction.Id,
			BidDate = DateTime.Now,
			UserId = EnterMenu.ActiveUser!.Id
		};

		Response r = Data.Bids.CreateBidForAuction(bid);
		if (r.Code == 1)
		{
			Helper.ReadAndPause(r.Message);
			return;
		}
		Data.Notifications.Add(bid.AuctionId, SelectAuction.Auction.SellerId,
			$"{EnterMenu.ActiveUser.Username} placed a bid with {bid.Amount}kr on your auction: {SelectAuction.Auction.Item.Name}");

		if (bids.Length >= 1)
		{
			Bid b = bids[^1];
			Data.Notifications.Add(b.AuctionId, b.UserId, $"Someone has placed a higher bid on auction: {SelectAuction.Auction.Item.Name}");
		}

	}

	static decimal GetMinimumBidincrease(decimal current) => current switch
	{
		< 20m => 1m,
		< 100m => 5m,
		< 150m => 10m,
		< 300m => 15m,
		< 500m => 20m,
		< 1000m => 25m,
		< 2500m => 40m,
		< 3000m => 50m,
		< 5000m => 100m,
		< 10000m => 250m,
		_ => 500m
	};
}