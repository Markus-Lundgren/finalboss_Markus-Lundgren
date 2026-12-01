namespace Auction.UserDisplay;

using Auction.Core;
class Program
{
	static void Main(string[] args)
	{
		Console.WriteLine("====Auction menu====");
		Thread firstThread = new Thread(Login);
		Thread secondThread = new Thread(MainMenu.Show);

		secondThread.Start();
		firstThread.Start();

	}

	static void CreateUser()
	{
		Console.WriteLine("Test add user");

		User u = new();
		Console.Write("Enter username: ");
		u.Username = Console.ReadLine()!;

		Console.Write("Enter email: ");
		u.Email = Console.ReadLine()!;

		Console.Write("Enter SSN: ");
		u.SSN = Console.ReadLine()!;

		Console.Write("Enter adress: ");
		u.Adress = Console.ReadLine()!;

		Console.Write("Enter password: ");
		u.Password = Console.ReadLine()!;

		Response r = Data.Users.Create(u);
		if (r.Code == 1)
		{
			Console.WriteLine(r.Message);
		}
	}

	static void Login()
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
			Console.WriteLine(user.Username);
	}
}
