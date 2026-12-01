namespace Auction.UserDisplay;

using Auction.Core;

public class MainMenu : IMenu
{
	private static readonly Dictionary<string, IMenuOption> _options = new() { };
	public User? ActiveUser;

	public MainMenu(User? user) => ActiveUser = user;
	public void Show()
	{
		Console.Clear();
		Console.WriteLine("====Main menu====\n");
	}
}