namespace WarCardGame.models;


public class Game
{
    private int _result;
    private int _numberOfPlayer;
    private GameCard _gameCards = new GameCard();
    private List<Player> players = new List<Player>();

    public Game()
    {
        StartGame();
    }

    public void RestOfCard()
    {
       
    }


    private void StartGame()
    {

        do
        {
            Console.WriteLine("Please enter a number of player ! :");
        } while (!int.TryParse(Console.ReadLine(), out _result) || _result < 2);

        _numberOfPlayer = _result;

        // we calculate the number of cards to discard
        _gameCards.DiscardNumOfCard(_numberOfPlayer);

        // we distribute cards among the players
        List<Queue<Card>> playerDecks = _gameCards.Distribute(_numberOfPlayer);

        for (int i = 0; i < _numberOfPlayer; i++)
        {
            players.Add(new Player(name: $"Player{i + 1}",hands:playerDecks[i]));
        }
        



        
        int loop = 5;
        while (loop > 0)
        {
            NextSleeve();
            loop-=1;
        
        }

    }

    // Start sleeves
    private void NextSleeve()
    {
        // the card on table in a queue
        List<Card> cardOnTable = new List<Card>();

        foreach (Player player in players)
        {
            cardOnTable.Add(player.DropNextCard());
        }

        // display the card
        for (int i = 0; i < 7; i++)
        {
            string title = "";
            string line = "";

            for (int j = 0; j < players.Count; j++)
            {
                if (i == 0)
                {
                    title += "   " + players[j].name + "   ";
                }

                line += cardOnTable[j].ToString().Split("\n")[i] + "  ";
            }

            if (i == 0) Console.WriteLine($"{title}\n");
            Console.WriteLine(line);
        }

        //we check the max
        List<int> allValueOnTable = cardOnTable.Select(c => c.value).ToList();
        int maxValue = allValueOnTable.Max();

        var winners = players.Select((player, index) => new
        {
            Player = player,
            Index = index,
            Card = cardOnTable[index]
        }).Where(x => x.Card.value == maxValue).ToList();

        if (winners.Count == 1)
        {
            winners.ElementAt(0).Player.AddCards(cardOnTable.ToArray());
        }

        foreach (Player player in players)
        {
            Console.WriteLine(player.DeckSize());
        }

    }


}