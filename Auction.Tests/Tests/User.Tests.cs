using Auction.Core;
using Auction.Tests;

public class UserTests
{
	[Fact]
	public void TryLogin_NoUserRegisteredError()
	{
		string email = "unregistered mail";
		string password = "wrong password";

		IUserData userData = new FakeUserAdapter();

		userData.Create(new User
		{
			Username = "test",
			Email = "test@mail.com",
			Password = "test",
			SSN = "test1234",
			IsSuspended = false,
			IsDeleted = false,
			Adress = "Test"
		});

		Response userResponse = userData.Login(email, password, out var user);

		Assert.Equal($"No user found with email: {email}", userResponse.Message);
	}

	[Fact]
	public void TryLogin_WrongPasswordError()
	{
		string email = "test@mail.com";
		string password = "wrong password";
		IUserData userData = new FakeUserAdapter();
		userData.Create(new User
		{
			Username = "test",
			Email = "test@mail.com",
			Password = "test",
			SSN = "test1234",
			IsSuspended = false,
			IsDeleted = false,
			Adress = "Test"
		});

		Response userResponse = userData.Login(email, password, out var user);

		Assert.Equal($"Wrong password!", userResponse.Message);
	}

	[Fact]
	public void TryLogin_UserSuspendedError()
	{
		string email = "suspended@mail.com";
		string password = "suspended";

		User u = new User
		{
			Username = "Suspended",
			Email = "suspended@mail.com",
			Password = "suspended",
			SSN = "test1234",
			IsSuspended = true,
			IsDeleted = false,
			Adress = "Test"
		};

		IUserData userData = new FakeUserAdapter();
		userData.Create(u);

		userData.Suspend(1);

		Response r = userData.Login(email, password, out var user);

		Assert.Equal($"{u.Username} | Your account is suspended.", r.Message);

	}

	[Fact]
	public void TryLogin_SuccessfulLoginError()
	{
		string email = "test@mail.com";
		string password = "test";

		IUserData userData = new FakeUserAdapter();
		userData.Create(new User
		{
			Username = "test",
			Email = "test@mail.com",
			Password = "test",
			SSN = "test1234",
			IsSuspended = false,
			IsDeleted = false,
			Adress = "Test"
		});

		Response userResponse = userData.Login(email, password, out var user);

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

		IUserData userData = new FakeUserAdapter();

		Response r1 = userData.Create(new User
		{
			Username = "test",
			Email = "test@mail.com",
			Password = "test",
			SSN = "test1234",
			IsSuspended = false,
			IsDeleted = false,
			Adress = "Test"
		});

		Response r = userData.Create(new User
		{
			Username = "test2",
			Email = "test@mail.com",
			Password = "test",
			SSN = "test1244",
			IsSuspended = false,
			IsDeleted = false,
			Adress = "Test"
		});

		Assert.Equal($"{u.Email} is already registered to another account.", r.Message);
	}
}