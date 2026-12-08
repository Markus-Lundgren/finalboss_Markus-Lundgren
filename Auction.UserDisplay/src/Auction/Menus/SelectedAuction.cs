namespace Auction.UserDisplay;

using Auction.Core;

public class SelectedAuction : IMenu
{
	private readonly Dictionary<string, IMenuOption> _options = new()
	{
		["1"] = new Publish()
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
			Console.WriteLine($"====Auction: {SelectUserAuction.Auction.Id}{(SelectUserAuction.Auction.Item is null ? "" : $" | {SelectUserAuction.Auction.Item.Name}")}====\n");

			Console.WriteLine(SelectUserAuction.Auction.Card());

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