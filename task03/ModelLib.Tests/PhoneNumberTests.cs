using ModelLib;

namespace ModelLib.Tests;

public class PhoneNumberTests
{
    [Theory]
    [MemberData(nameof(ValidPhoneNumberData))]
    public void Can_create_phone_number_from_valid_string(string input, string expectedNumber, string expectedExt)
    {
        PhoneNumber phone = new PhoneNumber(input);

        Assert.Equal(expectedNumber, phone.Number);
        Assert.Equal(expectedExt, phone.Ext);
    }

    public static TheoryData<string, string, string> ValidPhoneNumberData()
    {
        return new TheoryData<string, string, string>
        {
            { "+7 (8362) 45-02-72", "+78362450272", "" },
            { "7 (8362) 45-02-72", "+78362450272", "" },
            { "8 (8362) 45-02-72", "+88362450272", "" },
            { "123", "+123", "" },
            { "+123", "+123", "" },
        };
    }

    [Theory]
    [MemberData(nameof(InvalidPhoneNumberData))]
    public void Cannot_create_phone_number_from_invalid_string(string input)
    {
        Assert.Throws<ArgumentException>(() => new PhoneNumber(input));
    }

    public static TheoryData<string> InvalidPhoneNumberData()
    {
        return new TheoryData<string>
        {
            { "" },
            { "   " },
            { "abc" },
            { "+" },
            { "++123" },
            { "12-34-abc" },
        };
    }

    [Theory]
    [MemberData(nameof(ToStringTestData))]
    public void Can_convert_to_string_representation(PhoneNumber phone, string expected)
    {
        Assert.Equal(expected, phone.ToString());
    }

    public static TheoryData<PhoneNumber, string> ToStringTestData()
    {
        return new TheoryData<PhoneNumber, string>
        {
            { new PhoneNumber("+7123"), "+7123" },
            { new PhoneNumber("123 x456"), "+123x456" },
            { new PhoneNumber("7 (123) 456"), "+7123456" },
        };
    }

    [Fact]
    public void Phone_numbers_with_same_values_are_equal()
    {
        PhoneNumber num1 = new PhoneNumber("+71234567890");
        PhoneNumber num2 = new PhoneNumber("7(123)456-78-90");

        Assert.Equal(num1, num2);
        Assert.True(num1.Equals(num2));
    }
}