namespace Auction.UserDisplay;

using Auction.Core;

public class EditDescription : IMenuOption
{
	public string Description => "Change description";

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
		if (SelectUserAuction.Auction.Item is null)
		{
			Helper.ReadAndPause("No item added for this auction!");
			return;
		}

		Console.WriteLine($"Current description: {SelectUserAuction.Auction.Item.Description}");

		string description = Helper.ValidateStringInput("Enter new description: ");
		Data.AuctionItems.UpdateDescription(SelectUserAuction.Auction.Id, description);
	}
}