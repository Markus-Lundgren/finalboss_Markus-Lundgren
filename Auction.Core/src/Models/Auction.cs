namespace Auction.Core;

using System.Text;
public class Auction
{
	public int Id { get; set; }
	public int SellerId { get; set; }
	public int StatusId { get; set; }
	public DateTime CreationDate { get; set; }
	public DateTime LastUpdated { get; set; }
	public DateTime? EndTime { get; set; }
	public AuctionItem? Item { get; set; }
	public User? User;

	public string Card()
	{
		StringBuilder sb = new();

		sb.AppendLine("------------------------------------------");
		sb.AppendLine($"Auction id: {Id}");
		sb.AppendLine($"Seller: {(User is not null ? $"{User.Username} | Seller id: {SellerId}" : "No seller")}");
		sb.AppendLine($"Status: {(Status)StatusId}");

		sb.AppendLine($"{(Item is not null ? $"Item: {Item.Name}\nItem description: {Item.Description}" : $"No item added yet")}");
		sb.AppendLine($"Created: {CreationDate:yyyy-MM-dd HH:mm}");
		sb.AppendLine($"Updated: {LastUpdated:yyyy-MM-dd HH:mm}");
		sb.AppendLine(EndTime is not null ? $"Endtime: {EndTime:yyyy-MM-dd HH:mm}" : "");
		sb.AppendLine("------------------------------------------");

		return sb.ToString();
	}
}