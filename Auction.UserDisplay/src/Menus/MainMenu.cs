namespace Auction.UserDisplay;

public class MainMenu : IMenu
{
	private readonly Dictionary<string, IMenuOption> _options;
	public static void Show()
	{
		Console.WriteLine("Testa");
	}
}