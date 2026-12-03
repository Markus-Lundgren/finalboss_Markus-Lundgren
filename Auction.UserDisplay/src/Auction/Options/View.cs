namespace Auction.UserDisplay;

using Auction.Core;

public class View : IMenuOption
{
	public string Description => "Show active auctions";

	public void Execute()
	{
		if (EnterMenu.ActiveUser is null)
		{
			Console.WriteLine("Something went wrong! No user is signed in");
			return;
		}
		Auction[] auctions = Data.Auctions.GetAll();

		if (auctions.Length > 0 && auctions.All(a => a.StatusId == 2))
		{
			foreach (Auction a in auctions)
			{
				if ((Status)a.StatusId == Status.Ongoing)
				{
					Console.WriteLine(a.Card());
				}
			}
		}
		else
		{
			Helper.ReadAndPause("There are no ongoing auctions!");
		}
	}
}