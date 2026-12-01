using Auction.Core;

public class UserTests
{
	[Fact]
	public void TryLogin_NoUserRegisteredError()
	{
		string email = "unregistered mail";
		string password = "wrong password";

		Response userResponse = Data.Users.Login(email, password, out var user);

		Assert.Equal($"No user found with email: {email}", userResponse.Message);
	}

	[Fact]
	public void TryLogin_WrongPasswordError()
	{
		string email = "test@mail.com";
		string password = "wrong password";

		Response userResponse = Data.Users.Login(email, password, out var user);

		Assert.Equal($"Wrong password!", userResponse.Message);
	}

	[Fact]
	public void TryLogin_UserSuspendedError()
	{
		string email = "suspended@mail.com";
		string password = "suspended";

		Response r = Data.Users.Login(email, password, out var user);

		Assert.Equal($"Suspended | Your account is suspended.", r.Message);

	}

	[Fact]
	public void TryLogin_SuccessfulLoginError()
	{
		string email = "test@mail.com";
		string password = "test";

		Response userResponse = Data.Users.Login(email, password, out var user);

		Assert.Equal("", userResponse.Message);
	}


	[Fact]
	public void TryCreateAccount_EmailAlreadyExistError()
	{
		User u = new()
		{
			Username = "user",
			Email = "test@mail.com",
			Password = "test",
			SSN = "test1234"
		};

		Response r = Data.Users.Create(u);

		Assert.Equal($"{u.Email} is already registered to another account.", r.Message);
	}
}