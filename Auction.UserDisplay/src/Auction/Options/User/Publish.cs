namespace Auction.UserDisplay;

using Auction.Core;

public class Publish : IMenuOption
{
	public string Label => "Publish auction";

	public void Execute()
	{
		if (GlobalUser.User is null)
		{
			Helper.ReadAndPause("Something went wrong! No user is signed in");
			return;
		}
		if (GlobalAuction.Auction is null)
		{
			Helper.ReadAndPause("Something went wrong! No auction is selected");
			return;
		}
		if (GlobalAuction.Auction.StatusId == 2)
		{
			Helper.ReadAndPause("This auction is already published!");
			return;
		}
		if (GlobalAuction.Auction.StatusId == 3)
		{
			Helper.ReadAndPause("This auction is sold!");
			return;
		}
		if (GlobalAuction.Auction.Item is null)
		{
			Helper.ReadAndPause("No item is added for this auction!");
			return;
		}

		int days;
		do
			Console.Write("Enter days to publish (1-31): ");
		while (!int.TryParse(Console.ReadLine(), out days) || days < 1 || days > 31);

		DateTime endDate = DateTime.Now.AddDays(days);

		GlobalAuction.Auction.CreationDate = DateTime.Now;
		GlobalAuction.Auction.EndTime = endDate;
		Data.Auctions.Publish(GlobalAuction.Auction.Id, endDate);
	}
}