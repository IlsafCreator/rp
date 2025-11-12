using StringLib;

namespace StringLib.Tests;

public class TextUtilTest
{
    [Theory]
    [MemberData(nameof(SplitIntoWordParams))]
    public void Can_split_into_words(string input, string[] expected)
    {
        List<string> result = TextUtil.SplitIntoWords(input);
        Assert.Equal(expected, result);
    }

    [Theory]
    [MemberData(nameof(CountSentencesParams))]
    public void Can_count_sentences(string input, int expected)
    {
        int result = TextUtil.CountSentences(input);
        Assert.Equal(expected, result);
    }

    public static TheoryData<string, string[]> SplitIntoWordParams()
    {
        return new TheoryData<string, string[]>
        {
            // Апостроф считается частью слова
            { "Can't do that", ["Can't", "do", "that"] },

            // Буква "Ё" считается частью слова
            { "Ёжик в тумане", ["Ёжик", "в", "тумане"] },
            { "Уж замуж невтерпёж", ["Уж", "замуж", "невтерпёж"] },

            // Дефис в середине считается частью слова
            { "Что-нибудь хорошее", ["Что-нибудь", "хорошее"] },
            { "mother-in-law's", ["mother-in-law's"] },
            { "up-to-date", ["up-to-date"] },
            { "Привет-пока", ["Привет-пока"] },

            // Слова из одной буквы допускаются
            { "Ну и о чём речь?", ["Ну", "и", "о", "чём", "речь"] },

            // Смена регистра не мешает разделению на слова
            { "HeLLo WoRLd", ["HeLLo", "WoRLd"] },
            { "UpperCamelCase or lowerCamelCase?", ["UpperCamelCase", "or", "lowerCamelCase"] },

            // Цифры не считаются частью слова
            { "word123", ["word"] },
            { "123word", ["word"] },
            { "word123abc", ["word", "abc"] },

            // Знаки препинания не считаются частью слова
            { "C# is awesome", ["C", "is", "awesome"] },
            { "Hello, мир!", ["Hello", "мир"] },
            { "Много   пробелов", ["Много", "пробелов"] },

            // Пустые строки, пробелы, знаки препинания
            { null!, [] },
            { "", [] },
            { "   \t\n", [] },
            { "!@#$%^&*() 12345", [] },
            { "\"", [] },

            // Пограничные случаи с апострофами и дефисами
            { "-привет", ["привет"] },
            { "привет-", ["привет"] },
            { "'hello", ["hello"] },
            { "hello'", ["hello"] },
            { "--привет--", ["привет"] },
            { "''hello''", ["hello"] },
            { "'a-b'", ["a-b"] },
            { "--", [] },
            { "'", [] },
        };
    }

    public static TheoryData<string, int> CountSentencesParams()
    {
        return new TheoryData<string, int>
        {
            // Основные сценарии
            { "Hello! Are you OK?", 2 },
            { "Съешь же ещё этих мягких французских булок, да выпей чаю.", 1 },
            { "Смеркалось...", 1 },
            { "Статья 1.2.1 пункт 8.", 2 },

            // Пограничные случаи
            { null!, 0 },
            { "", 0 },
            { "   ", 0 },
            { "Just one sentence.", 1 },
            { "First. Second! Third?", 3 },

            // Случаи без предложений (нет конечных знаков препинания)
            { "Hello world", 0 },
            { "Just text without end", 0 },

            // Сложные случаи с разными языками
            { "Привет! Hello! Как дела? How are you?", 4 },
            { "Mixed: English и русский текст!", 1 },

            // Многоточия и повторяющиеся знаки
            { "Wow!!! Really???", 2 },
            { "Ends with... Multiple dots.....", 2 },

            // Аббревиатуры и сокращения
            { "Это тест. Т.е. проверка.", 2 },  // "Т.е." считается как два предложения
        };
    }
}