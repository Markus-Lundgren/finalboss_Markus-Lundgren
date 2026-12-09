using System.Text;

namespace Auction.Core;

public class AuctionItem
{
	public int AuctionId { get; set; }
	public int CategoryId { get; set; }
	public string Name { get; set; }
	public string Description { get; set; }
	public decimal MinimumBid { get; set; }
	public decimal? BuyNowPrice { get; set; } = null;

	public Category? Category;

	public string Card()
	{
		StringBuilder sb = new();
		sb.AppendLine($"| Item: {Name}");
		sb.AppendLine($"| Item description: {Description}");
		sb.AppendLine($"| Category: {(Category is not null ? $"{Category.Name}" : "None")}");
		sb.AppendLine($"| Reserve price: {MinimumBid}kr");
		sb.AppendLine($"| {(BuyNowPrice is not null ? $"Buy now: {BuyNowPrice}kr" : "")}");
		return sb.ToString();
	}
}