using App.Exceptions;
using App.Interfaces;
using App.Services;
using Domain.Enums;
using Domain.Models;
using Moq;

namespace AppTests;

public class AuthorizationServiceTests
{
	private readonly Mock<IUnitOfWork> _uow = new();
	private readonly Mock<IUserRepository> _userRepo = new();

	public AuthorizationServiceTests()
	{
		_uow.SetupGet(x => x.UserRepository).Returns(_userRepo.Object);
	}

	[Fact]
	public async Task Login_Success()
	{
		var user = new User("login", "pass", UserRole.Admin);
		_userRepo.Setup(x => x.GetByLogin("login")).ReturnsAsync(user);

		var service = new AuthorizationService(_uow.Object);

		var role = await service.LoginAsync("login", "pass");

		Assert.Equal(UserRole.Admin, role);
	}

	[Fact]
	public async Task Login_UserNotFound_Throws()
	{
		_userRepo.Setup(x => x.GetByLogin("login")).ReturnsAsync((User)null!);

		var service = new AuthorizationService(_uow.Object);

		await Assert.ThrowsAsync<AuthorizationException>(() =>
			service.LoginAsync("login", "pass"));
	}

	[Fact]
	public async Task Login_InvalidPassword_Throws()
	{
		var user = new User("login", "correct", UserRole.Admin);
		_userRepo.Setup(x => x.GetByLogin("login")).ReturnsAsync(user);

		var service = new AuthorizationService(_uow.Object);

		await Assert.ThrowsAsync<AuthorizationException>(() =>
			service.LoginAsync("login", "wrong"));
	}

	[Fact]
	public void RequireRole_Success()
	{
		AuthorizationService.RequireRole(UserRole.Admin, UserRole.Admin, UserRole.Seller);
	}

	[Fact]
	public void RequireRole_Fail_Throws()
	{
		Assert.Throws<AccessDeniedException>(() =>
			AuthorizationService.RequireRole(UserRole.Seller, UserRole.Admin));
	}
}