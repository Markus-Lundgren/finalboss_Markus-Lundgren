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

	bool Validate(string password)
	{
		if (string.IsNullOrWhiteSpace(password))
		{
			Console.WriteLine("Password can't be empty");
			return false;
		}
		if (password.Length < 8)
		{
			Console.WriteLine("Password must be longer than 8 characters");
			return false;
		}
		if (!password.Any(char.IsDigit))
		{
			Console.WriteLine("Password must contain at least one number");
			return false;
		}
		if (!password.Any(char.IsLetter))
		{
			Console.WriteLine("Password must contain at least one letter");
			return false;
		}
		if (!password.Any(char.IsUpper))
		{
			Console.WriteLine("Password must contain at least one upper case letter");
			return false;
		}
		if (!password.Any(char.IsLower))
		{
			Console.WriteLine("Password must contain at least one lower case letter");
			return false;
		}
		return true;
	}
}