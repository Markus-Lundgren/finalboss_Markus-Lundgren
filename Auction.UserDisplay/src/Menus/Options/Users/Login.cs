namespace Auction.UserDisplay;

using System.Text;
using Auction.Core;
public class Login : IMenuOption
{
	private readonly IUserData _userData;
	public string Description => "Sign in";
	public User? ActiveUser;

	public Login(IUserData userData) => _userData = userData;

	public Login() : this(new UserDataAdapter()) { }
	public void Execute()
	{
		Console.Write("Enter email: ");
		string email = Console.ReadLine()!;
		string password = GetPassword();

		Response response = Data.Users.Login(email, password, out User? user);

		if (response.Code == 1)
		{
			Helper.ReadAndPause(response.Message);
			return;
		}
		if (user is not null)
		{
			Console.WriteLine(user.Username);
			EnterMenu.ActiveUser = user;
			MainMenu main = new();
			main.Show();
		}
	}

	public static string GetPassword(string message = "\nEnter password: ")
	{
		Console.Write(message);
		StringBuilder sb = new();
		int cursorLeft = Console.CursorLeft;
		int cursorTop = Console.CursorTop;

		while (true)
		{
			ConsoleKeyInfo keyInfo = Console.ReadKey(intercept: true);

			if (keyInfo.Key == ConsoleKey.Enter)
			{
				break;
			}

			if ((keyInfo.Key == ConsoleKey.Backspace || keyInfo.Key == ConsoleKey.Delete) && sb.Length > 0)
			{
				sb.Remove(sb.Length - 1, 1);
				int currentCol = cursorLeft + sb.Length;
				Console.SetCursorPosition(currentCol, cursorTop);
				Console.Write(' ');
				Console.SetCursorPosition(currentCol, cursorTop);
			}

			if (!char.IsControl(keyInfo.KeyChar))
			{
				sb.Append(keyInfo.KeyChar);
				Console.Write('*');
			}
		}

		return sb.ToString();
	}
}