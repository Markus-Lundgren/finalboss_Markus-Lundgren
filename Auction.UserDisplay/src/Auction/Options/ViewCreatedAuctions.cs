namespace Auction.UserDisplay;

using Auction.Core;

public class ViewCreatedAuctions : IMenuOption
{
	public string Description => "Show your auctions";

	public void Execute()
	{
		if (EnterMenu.ActiveUser is null)
		{
			Console.WriteLine("Something went wrong! No user is signed in");
			return;
		}
		CreatedAuctions ca = new();
		ca.Show();
	}
}