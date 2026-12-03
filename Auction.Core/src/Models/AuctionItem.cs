namespace Auction.Core;

public class AuctionItem
{
	public int AuctionId { get; set; }
	public int CategoryId { get; set; }
	public string Name { get; set; }
	public string Description { get; set; }
	public decimal MinimumBid { get; set; }
	public decimal? BuyNowPrice { get; set; } = null;
}