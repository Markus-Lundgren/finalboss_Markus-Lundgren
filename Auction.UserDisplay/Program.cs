namespace Auction.UserDisplay;

using Auction.Core;
class Program
{
	static void Main(string[] args)
	{
		Console.WriteLine("====Auction menu====");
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

		(User?, Response) userResponse = Data.Users.Login(email, password);

		User? u = userResponse.Item1;
		Response r = userResponse.Item2;

		if (userResponse.Item2.Code == 1)
		{
			Console.WriteLine(userResponse.Item2.Message);
			return;
		}
		Console.WriteLine(u.Username);
	}
}
