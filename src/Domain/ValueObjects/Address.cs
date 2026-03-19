using System.Text.RegularExpressions;

namespace Domain.ValueObjects;

public sealed record Address
{
	private const int MAX_LENGTH = 8;
	private static readonly Regex AddressRegex = new Regex(@"^[0-9][A-Z]-\d{2}-\d{2}$", RegexOptions.Compiled);

	public string Value { get; }

	private Address(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
			throw new ArgumentException("Address cannot be empty.", nameof(value));

		if (value.Length != MAX_LENGTH)
			throw new ArgumentException($"Address must be exactly {MAX_LENGTH} characters long.", nameof(value));

		if (!AddressRegex.IsMatch(value))
			throw new ArgumentException("Address format is invalid. Example: 4A-03-11", nameof(value));

		Value = value;
	}

	public static Address From(string address)
	{
		return new Address(address);
	}

	public override string ToString() => Value;
	public static implicit operator string(Address address) => address.ToString();
}