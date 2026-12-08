namespace Auction.UserDisplay;

using Auction.Core;

public class ViewAuction : IMenu
{
	//MÅSTE GÖRA VAL ATT VÄLJA EN AUKTION
	//DÄREFTER KOMMER ANVÄNDAREN FÅ VÄLJA AUKTION OCH SEN KOMMA TILL EN NY MENY DÄR MAN KAN KOLLA BUDHISTORIK, OCH LÄGGA BUD
	private readonly Dictionary<string, IMenuOption> _options = new()
	{
		["1"] = new SelectAuction()
	};
	public void Show()
	{
		if (EnterMenu.ActiveUser is null)
			return;
		if (SelectUserAuction.Auction is null)
			return;

		while (true)
		{
			Console.Clear();
			Console.WriteLine($"====All auctions====\n");

			Auction[] auctions = Data.Auctions.GetAll();

			if (auctions.Length > 0)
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

			foreach (var option in _options)
			{
				Console.WriteLine($"{option.Key}. {option.Value.Description}");
			}
			Console.WriteLine("E. Go back");
			ConsoleKey key = Console.ReadKey(intercept: true).Key;

			switch (key)
			{
				case ConsoleKey.D1:
				case ConsoleKey.NumPad1:
					_options.TryGetValue("1", out IMenuOption? view);
					if (view is null)
					{
						Console.WriteLine("Something went wrong");
						break;
					}

					view.Execute();
					break;
				case ConsoleKey.E:
					SelectUserAuction.Auction = null;
					return;
				default:
					Helper.ReadAndPause("Not an option!");
					break;
			}
		}
	}
}