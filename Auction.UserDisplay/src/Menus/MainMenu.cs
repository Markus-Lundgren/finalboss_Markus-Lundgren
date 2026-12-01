namespace Auction.UserDisplay;

using Auction.Core;

public class MainMenu : IMenu
{
	public User? ActiveUser;

	public MainMenu(User? user) => ActiveUser = user;
	public void Show()
	{

	}
}