namespace Auction.UserDisplay;

using System.Text;
using Auction.Core;
public class Login : IMenuOption
{
	private readonly IUserData _userData;
	public string Label => "Sign in";
	public Login(IUserData userData) => _userData = userData;

	public Login() : this(new UserDataAdapter()) { }
	public void Execute()
	{
		Console.Write("Enter email: ");
		string email = Console.ReadLine()!;
		string password = Helper.GetPassword();

		Response response = Data.Users.Login(email.ToLower().Trim(), password, out User? user);

		if (response.Code == 1)
		{
			Helper.ReadAndPause(response.Message);
			return;
		}
		if (user is not null)
		{
			Console.WriteLine(user.Username);
			GlobalUser.User = user;
			MainMenu main = new();
			main.Show();
		}
	}
}