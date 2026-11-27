namespace Auction.Core;

public class Auction
{
	public int Id { get; set; }
	public int SellerId { get; set; }
	public int StatusId { get; set; }
	public DateTime CreationDate { get; set; }
	public DateTime LastUpdated { get; set; }
	public DateTime? EndTime { get; set; }
	public AuctionItem? Item { get; set; }
}