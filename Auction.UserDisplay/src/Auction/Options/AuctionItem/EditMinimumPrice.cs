namespace Auction.UserDisplay;

using Auction.Core;

public class EditMinimumPrice : IMenuOption
{
	public string Label => "Change minimum bid price";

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

		Console.WriteLine($"Current minimum bid price: {GlobalAuction.Auction.Item.MinimumBid}");

		decimal minimum;

		do
			minimum = Helper.ValidateDecimalInput("Enter new minimum bid price: ");
		while (minimum < 0);

		Data.AuctionItems.UpdateMinimumPrice(GlobalAuction.Auction.Id, minimum);
	}
}