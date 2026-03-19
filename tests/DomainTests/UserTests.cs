using Domain.Enums;
using Domain.Models;

namespace DomainTests;

public class UserTests
{
	[Fact]
	public void Create_Valid()
	{
		var user = new User("login", "pass", UserRole.Admin);

		Assert.Equal("login", user.Login);
		Assert.Equal(UserRole.Admin, user.Role);
	}

	[Fact]
	public void Create_EmptyLogin_Throws()
	{
		Assert.Throws<ArgumentNullException>(() =>
			new User("", "pass", UserRole.Admin));
	}

	[Fact]
	public void Create_EmptyPassword_Throws()
	{
		Assert.Throws<ArgumentNullException>(() =>
			new User("login", "", UserRole.Admin));
	}

	[Fact]
	public void Create_LongLogin_Throws()
	{
		var longStr = new string('a', 21);

		Assert.Throws<ArgumentOutOfRangeException>(() =>
			new User(longStr, "pass", UserRole.Admin));
	}

	[Fact]
	public void Create_LongPassword_Throws()
	{
		var longStr = new string('a', 21);

		Assert.Throws<ArgumentOutOfRangeException>(() =>
			new User("login", longStr, UserRole.Admin));
	}
}