using Domain.Models;

namespace App.Interfaces;

public interface IUserRepository
{
	Task<User?> GetByLogin(string login);
}