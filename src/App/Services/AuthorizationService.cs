using App.Exceptions;
using App.Interfaces;
using Domain.Enums;

namespace App.Services;

public class AuthorizationService(IUnitOfWork unitOfWork)
{
	public static void RequireRole(UserRole role, params UserRole[] roles)
	{
		if (!roles.Contains(role)) throw new AccessDeniedException(nameof(role));
	}

	public async Task<UserRole> LoginAsync(string login, string password)
	{
		var user = await unitOfWork.UserRepository.GetByLogin(login)
			?? throw new AuthorizationException("User not found.");

		if (user.Password != password)
			throw new AuthorizationException($"Invalid {nameof(password)}.");

		return user.Role;
	}
}