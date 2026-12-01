namespace Auction.UserDisplay;

using Auction.Core;
public class Login : IMenuOption
{
	public string Description => "Sign in";
	public User? ActiveUser;

	public void Execute()
	{
		Console.Write("Enter email: ");
		string email = Console.ReadLine()!;
		Console.Write("Enter password: ");
		string password = Console.ReadLine()!;

		Response response = Data.Users.Login(email, password, out User? user);

		if (response.Code == 1)
		{
			Console.WriteLine(response.Message);
			return;
		}
		if (user is not null)
		{
			Console.WriteLine(user.Username);
			ActiveUser = user;
		}
	}
}