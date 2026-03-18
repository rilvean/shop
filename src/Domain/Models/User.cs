using Domain.Enums;

namespace Domain.Models;

public class User
{
	private const int STRING_MAX_LENGTH = 20;

	private string _login = null!;
	private string _password = null!;

	public Guid Id { get; private set; } = Guid.NewGuid();

	public string Login
	{
		get => _login;
		private set
		{
			if (string.IsNullOrWhiteSpace(value)) throw new ArgumentNullException(nameof(Login));
			if (value.Length > STRING_MAX_LENGTH) throw new ArgumentOutOfRangeException(nameof(Login));
			_login = value;
		}
	}

	public string Password
	{
		get => _password;
		private set
		{
			if (string.IsNullOrWhiteSpace(value)) throw new ArgumentNullException(nameof(Password));
			if (value.Length > STRING_MAX_LENGTH) throw new ArgumentOutOfRangeException(nameof(Password));
			_password = value;
		}
	}

	public UserRole Role { get; private set; }

	private User() { }

	public User(string login, string password, UserRole role)
	{
		Login = login;
		Password = password;
		Role = role;
	}
}
