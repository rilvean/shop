using Domain.ValueObjects;

namespace DomainTests;

public class AddressTests
{
	[Theory]
	[InlineData("4A-03-11")]
	[InlineData("1B-99-99")]
	public void From_ValidAddress_CreatesInstance(string value)
	{
		var address = Address.From(value);

		Assert.Equal(value, address.Value);
		Assert.Equal(value, address.ToString());
	}

	[Theory]
	[InlineData(null)]
	[InlineData("")]
	[InlineData("    ")]
	public void From_EmptyOrNull_Throws(string value)
	{
		Assert.Throws<ArgumentException>(() => Address.From(value!));
	}

	[Theory]
	[InlineData("123-45-67")]   // first char must be digit + uppercase letter
	[InlineData("4a-03-11")]    // lowercase letter invalid
	[InlineData("4A-3-11")]     // second part must be 2 digits
	[InlineData("4A-03-1")]     // last part must be 2 digits
	[InlineData("4A-03-111")]   // too long
	[InlineData("AA-03-11")]    // first char not digit
	public void From_InvalidFormat_Throws(string value)
	{
		Assert.Throws<ArgumentException>(() => Address.From(value));
	}

	[Fact]
	public void ImplicitConversion_ToString_Works()
	{
		var address = Address.From("4A-03-11");

		string str = address;

		Assert.Equal("4A-03-11", str);
	}
}