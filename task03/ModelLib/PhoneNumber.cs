using System.Text.RegularExpressions;

namespace ModelLib;

public class PhoneNumber
{
    public PhoneNumber(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            throw new ArgumentException("Phone number cannot be empty");
        }

        // Удаляем пробелы, дефисы, круглые скобки
        string cleaned = Regex.Replace(text, @"[\s\-\(\)]", "");

        // Разделяем основной номер и добавочный
        string[] parts = cleaned.Split('x', 'X', StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length == 0)
        {
            throw new ArgumentException("Invalid phone number format");
        }

        string mainNumber = parts[0];
        string extension = parts.Length > 1 ? parts[1] : "";

        // Проверяем и нормализуем основной номер
        if (!IsValidPhoneNumber(mainNumber))
        {
            throw new ArgumentException("Invalid phone number format");
        }

        Number = NormalizeNumber(mainNumber);
        Ext = extension;
    }

    public string Number { get; }

    public string Ext { get; }

    private static bool IsValidPhoneNumber(string number)
    {
        // Допускаем номера с + в начале и без него
        // Должны содержать только цифры, возможен + в начале
        if (string.IsNullOrEmpty(number))
        {
            return false;
        }

        string digitsOnly = number.StartsWith('+') ? number[1..] : number;

        // Проверяем, что остались только цифры
        return digitsOnly.All(char.IsDigit) && digitsOnly.Length >= 1;
    }

    private static string NormalizeNumber(string number)
    {
        string digitsOnly = number.StartsWith('+') ? number[1..] : number;

        // Добавляем + в начало
        return $"+{digitsOnly}";
    }

#pragma warning disable SA1202
    public override string ToString()
#pragma warning restore SA1202
    {
        return string.IsNullOrEmpty(Ext) ? Number : $"{Number}x{Ext}";
    }

    public override bool Equals(object? obj)
    {
        return obj is PhoneNumber other &&
               Number == other.Number &&
               Ext == other.Ext;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Number, Ext);
    }
}