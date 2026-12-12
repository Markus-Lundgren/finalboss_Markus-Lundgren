namespace Auction.Core;

public class Payment
{
	public int Id { get; set; }
	public int AuctionId { get; set; }
	public int UserId { get; set; }
	public decimal Amount { get; set; }
	public DateTime CreatedAt { get; set; }
	public DateTime? PaidAt { get; set; }
}