using Auction.Core;

public class UserTests
{
	[Fact]
	public void TryLogin_NoUserRegisteredError()
	{
		string email = "unregistered mail";
		string password = "wrong password";

		(User?, Response) userResponse = Data.Users.Login(email, password);

		Assert.Equal($"No user found with email: {email}", userResponse.Item2.Message);
	}

	[Fact]
	public void TryLogin_WrongPasswordError()
	{
		string email = "test@mail.com";
		string password = "wrong password";

		(User?, Response) userResponse = Data.Users.Login(email, password);

		Assert.Equal($"Wrong password!", userResponse.Item2.Message);
	}

	[Fact]
	public void TryLogin_UserSuspendedError()
	{
		string email = "suspended@mail.com";
		string password = "suspended";

		Response r = Data.Users.Login(email, password).Item2;

		Assert.Equal($"Suspended | Your account is suspended.", r.Message);

	}

	[Fact]
	public void TryLogin_SuccessfulLoginError()
	{
		string email = "test@mail.com";
		string password = "test";

		(User?, Response) userResponse = Data.Users.Login(email, password);

		Assert.Equal("", userResponse.Item2.Message);
	}
}