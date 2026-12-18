namespace Auction.UserDisplay;

using Auction.Core;
public class CreateUser : IMenuOption
{
	public string Label => "Create account";
	public void Execute()
	{
		Console.WriteLine("===Create an account===");
		User u = new();

		string username;
		string mail;
		string ssn;
		string password;
		string adress;

		do
		{
			Console.Write("Enter username: ");
			username = Console.ReadLine()!;
		}
		while (string.IsNullOrEmpty(username));

		do
		{
			Console.Write("\nEnter email: ");
			mail = Console.ReadLine()!;
		}
		while (string.IsNullOrWhiteSpace(mail) || !mail.Contains('@'));

		do
		{
			Console.Write("Enter SSN: ");
			ssn = (Console.ReadLine() ?? string.Empty).Replace("-", string.Empty).Trim();
		}
		while (ssn.Length != 12 || !ssn.All(char.IsDigit));

		do
		{
			Console.Write("Enter adress: ");
			adress = Console.ReadLine()!;
		}
		while (string.IsNullOrWhiteSpace(adress));

		while (true)
		{
			password = Helper.GetPassword();
			if (!Validate(password))
				continue;
			string passwordCheck = Helper.GetPassword("Enter password again: ");

			if (password != passwordCheck)
			{
				Console.WriteLine("Passwords does not match");
				continue;
			}
			break;
		}

		u.Username = username;
		u.Email = mail.ToLower().Trim();
		u.SSN = ssn;
		u.Adress = adress;
		u.Password = password;

		Response r = Data.Users.Create(u);

		if (!r.HasSucceeded)
		{
			Helper.ReadAndPause(r.Message);
			return;
		}

		GlobalUser.User = Data.Users.GetById(int.Parse(r.Message));
		MainMenu main = new();
		main.Show();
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
			Console.WriteLine("Password must be at least 8 characters");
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