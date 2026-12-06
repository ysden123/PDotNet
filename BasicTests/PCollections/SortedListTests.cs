namespace StulSoft.BasicTests;

public class SortedListTests
{
    private record Card(string Word, string Translation);

    [SetUp]
    public void Setup()
    {
    }

    [Test]
    public void AddTest()
    {
        SortedList<string, Card> cards = [];
        var card1 = new Card("word2", "translation2");
        cards.Add(card1.Word, card1);
        var card2 = new Card("word1", "translation1");
        cards.Add(card2.Word, card2);

        Assert.AreEqual(2, cards.Count);
        Assert.AreEqual(card1, cards.Values[1]);
        Assert.AreEqual(card2, cards.Values[0]);

        Assert.AreEqual("word1", cards.Values[0].Word);
        Assert.AreEqual("word2", cards.Values[1].Word);
    }

    [Test]
    public void EditTest()
    {
        var cards = new SortedList<string, Card>{
            { "word3", new Card("word3", "translation3") },
            { "word2", new Card("word2", "translation2") },
            { "word1", new Card("word1", "translation1") }
        };

        var cardUpdated = new Card("word22", "translation22");
        cards.Remove("word2");
        cards.Add(cardUpdated.Word, cardUpdated);
        
        Assert.AreEqual(3, cards.Count);
        Assert.AreEqual("word22", cards.Values[1].Word);
    }
}
