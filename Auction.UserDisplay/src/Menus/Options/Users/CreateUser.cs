namespace Auction.UserDisplay;

using Auction.Core;
public class CreateUser : IMenuOption
{
	public string Key => "2";

	public string Description => "Create an account";

	public void Execute()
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
}