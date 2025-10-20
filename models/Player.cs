namespace WarCardGame.models;


public class Player
{
    public string name { get; set; }
    private readonly Queue<Card> _deck;
    

        
    public Player(string name, Queue<Card> hands)
    {
        this.name = name;
        this._deck = hands;

    }

    public void AddCards(params Card[] cards)
    {
        Console.WriteLine($"========>{cards.Count()}");
        foreach (Card c in cards)
        {
          _deck.Enqueue(c);
        }
    }
        
    public Card DropNextCard()
    {
        return _deck.Dequeue();
    }

    public bool CheckZeroCard()
    {
        return _deck.Count > 0;
    }

    public int DeckSize()
    {
        return _deck.Count;
    }
    
}