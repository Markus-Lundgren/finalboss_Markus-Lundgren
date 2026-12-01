namespace Auction.Core;

public class User
{
	public int Id { get; set; }
	public string? Username { get; set; }
	public string? Email { get; set; }
	public string? Password { get; set; }
	public DateTime CreatedAt { get; set; }
	public bool IsSuspended { get; set; }
	public bool IsDeleted { get; set; }

	//Info about person behind username
	public string? SSN { get; set; }
	public string? Adress { get; set; }

	public List<Auction> AuctionWatchList = [];
}