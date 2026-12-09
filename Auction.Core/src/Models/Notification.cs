namespace Auction.Core;

public class Notification
{
	public int Id { get; set; }
	public int AuctionId { get; set; }
	public int UserId { get; set; }
	public string Message { get; set; } = "";
	public DateTime CreationDate { get; set; }
	public bool IsRead { get; set; }
}