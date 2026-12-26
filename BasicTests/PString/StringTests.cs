using System.Globalization;
using System.Text;

namespace StulSoft.BasicTests.PString;

public class StringTests
{
    [SetUp]
    public void Setup()
    {
    }

    [Test]
    public void RuneTest()
    {
        string text = "English, Русский, עיברית";

        foreach (Rune rune in text.EnumerateRunes())
        {
            UnicodeCategory category = Rune.GetUnicodeCategory(rune);
            Console.WriteLine($"{rune}  U+{rune.Value:X4}  {category}");
        }
    }
}
