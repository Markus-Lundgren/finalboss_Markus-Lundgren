namespace Auction.UserDisplay;

using Auction.Core;

public class MainMenu : IMenu
{
	private readonly Dictionary<string, IMenuOption> _options = new()
	{
		["1"] = new View()
	};
	public void Show()
	{
		Console.Clear();
		Console.WriteLine("====Main menu====\n");
	}
}