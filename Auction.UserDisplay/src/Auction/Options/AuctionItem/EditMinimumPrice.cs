namespace Auction.UserDisplay;

using Auction.Core;

public class EditMinimumPrice : IMenuOption
{
	public string Description => "Change minimum bid price";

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

		Console.WriteLine($"Current minimum bid price: {SelectUserAuction.Auction.Item.MinimumBid}");

		decimal minimum;

		do minimum = Helper.ValidateDecimalInput("Enter new minimum bid price: ");
		while (minimum < 0);

		Data.AuctionItems.UpdateMinimumPrice(SelectUserAuction.Auction.Id, minimum);
	}
}