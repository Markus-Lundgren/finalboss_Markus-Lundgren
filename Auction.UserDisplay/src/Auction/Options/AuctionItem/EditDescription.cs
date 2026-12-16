namespace Auction.UserDisplay;

using Auction.Core;

public class EditDescription : IMenuOption
{
	public string Label => "Change description";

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
		if (GlobalAuction.Auction.Item is null)
		{
			Helper.ReadAndPause("No item added for this auction!");
			return;
		}

		Console.WriteLine($"Current description: {GlobalAuction.Auction.Item.Description}");

		string description = Helper.ValidateStringInput("Enter new description: ");
		Data.AuctionItems.UpdateDescription(GlobalAuction.Auction.Id, description);
	}
}