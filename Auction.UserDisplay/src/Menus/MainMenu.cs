namespace Auction.UserDisplay;

public class MainMenu : IMenu
{
	public static User ActiveUser { get; private set; }
	public static void Show()
	{
		Console.WriteLine("Testa");
	}
}