namespace Auction.UserDisplay;

using Auction.Core;

public class RemoveFromWatchlist : IMenuOption
{
	public string Description => "Remove from watchlist";

	public void Execute()
	{
		if (SelectAuction.Auction is null)
			return;
		if (EnterMenu.ActiveUser is null)
			return;

		Auction[] auctions = [.. Data.AuctionWatchList.GetAllForUser(EnterMenu.ActiveUser.Id)];

		if (auctions.Length > 0)
		{
			Console.WriteLine($"{"Id",-3} | {"Item",-25} | {"Seller",-20}");
			Console.WriteLine("----+---------------------------+---------------");
			foreach (Auction a in auctions)
			{
				Console.WriteLine($"{a.Id,-3} | {$"{a.Item!.Name}{(a.StatusId != 2 ? $" ({((Status)a.StatusId).ToString()[0]})" : "")}",-25} | {$"{(a.User.Username is null ? "Deleted user" : $"{a.User!.Username}")}",-20}");
			}
		}
		else
		{
			Helper.ReadAndPause("Your watchlist is empty!");
			return;
		}

		int auctionId = Helper.ValidateIntInput("Enter auction id to remove from watchlist: ");

		if (auctions.Any(a => a.Id != auctionId))
		{
			Helper.ReadAndPause("This auction does not exist in your watchlist");
			return;
		}

		Data.AuctionWatchList.Remove(auctionId, EnterMenu.ActiveUser.Id);
		return;
	}
}