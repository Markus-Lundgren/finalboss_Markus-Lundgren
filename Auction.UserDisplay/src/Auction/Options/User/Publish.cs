namespace Auction.UserDisplay;

using Auction.Core;

public class Publish : IMenuOption
{
	public string Description => "Publish auction";

	public void Execute()
	{
		if (EnterMenu.ActiveUser is null)
		{
			Helper.ReadAndPause("Something went wrong! No user is signed in");
			return;
		}
		if (SelectUserAuction.Auction is null)
		{
			Helper.ReadAndPause("Something went wrong! No auction is selected");
			return;
		}
		if (SelectUserAuction.Auction.StatusId == 2)
		{
			Helper.ReadAndPause("This auction is already published!");
			return;
		}
		if (SelectUserAuction.Auction.StatusId == 3)
		{
			Helper.ReadAndPause("This auction is sold!");
			return;
		}
		if (SelectUserAuction.Auction.Item is null)
		{
			Helper.ReadAndPause("No item is added for this auction!");
			return;
		}
		int days;
		do
		{
			Console.Write("Enter days to publish (1-31): ");
		}
		while (!int.TryParse(Console.ReadLine(), out days) || days < 1 || days > 31);
		DateTime endDate = DateTime.Now.AddDays(days);

		SelectUserAuction.Auction.CreationDate = DateTime.Now;
		SelectUserAuction.Auction.EndTime = endDate;
		Data.Auctions.Publish(SelectUserAuction.Auction.Id, endDate);
	}
}