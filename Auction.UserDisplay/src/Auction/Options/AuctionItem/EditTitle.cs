namespace Auction.UserDisplay;

using Auction.Core;

public class EditTitle : IMenuOption
{
	public string Label => "Change name";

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
			Helper.ReadAndPause("Can't change the name of a published auction!");
			return;
		}
		if (GlobalAuction.Auction.Item is null)
		{
			Helper.ReadAndPause("No item added for this auction!");
			return;
		}

		Console.WriteLine($"Current name: {GlobalAuction.Auction.Item.Name}");

		string name = Helper.ValidateStringInput("Enter new title: ");
		Data.AuctionItems.UpdateName(GlobalAuction.Auction.Id, name);
	}
}