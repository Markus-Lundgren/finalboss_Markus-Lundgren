namespace Auction.UserDisplay;

using Auction.Core;

public class EditTitle : IMenuOption
{
	public string Description => "Change name";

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
			Helper.ReadAndPause("Can't change the name of a published auction!");
			return;
		}
		if (SelectUserAuction.Auction.Item is null)
		{
			Helper.ReadAndPause("No item added for this auction!");
			return;
		}

		Console.WriteLine($"Current name: {SelectUserAuction.Auction.Item.Name}");

		string name = Helper.ValidateStringInput("Enter new title: ");
		Data.AuctionItems.UpdateName(SelectUserAuction.Auction.Id, name);
	}
}