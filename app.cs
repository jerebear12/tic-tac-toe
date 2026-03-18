#!/usr/bin/dotnet run

using System.Text;

// Create game(to get board state)
var game = new TickTackToe();
// Ouput welcome message
//  Include board
Console.WriteLine($"\nTick-Tack-Toe\n\n{game.GetBoardState()}\n");
// Game loop
//  Until win, cat's game, or game ended by user input
var currentPlayer = TickTackToe.Player.X;
while (true)
{
    // X goes first
    //  Collect user input
    Console.Write($"{currentPlayer}'s turn! Enter the position on the board you want to mark, or 'q' to quit: ");

    var userInput = Console.ReadLine();

    if (userInput is null || userInput.Length > 1 || userInput == "q")
        return -1;

    if (!int.TryParse(userInput, out var position))
    {
        //  Error message on invalid position
        Console.WriteLine("Invalid input, try again!");
        continue;
    }

    if (position < TickTackToe.MinPosition || position > TickTackToe.MaxPosition)
        return -1;

    if (!game.TrySetMark(position, currentPlayer))
        continue;  // Have the player try again

    //  Allow ending of game
    var gameState = game.GetGameFinished();
    if (gameState is null)
    {
        // Switch player
        currentPlayer = currentPlayer == TickTackToe.Player.X ? TickTackToe.Player.O : TickTackToe.Player.X;
        // Print game state
        Console.WriteLine($"\n{game.GetBoardState()}\n");
        // Repeat until game is done
        continue;
    }
    else if (gameState == TickTackToe.FinishedGameState.CatsGame)
    {
        Console.WriteLine("\nCat's game! You tied. Try again if you dare...");
        break;
    }
    else if (gameState == TickTackToe.FinishedGameState.XWon)
    {
        Console.WriteLine("\nX won! Good game. O, get it together, there are prizes to win(ephemeral ones).");
        break;
    }
    else if (gameState == TickTackToe.FinishedGameState.OWon)
    {
        Console.WriteLine("\nO won! Good game! Statistically, you beat the odds O. X, you need more time in the simulations...");
        break;
    }
}
// Print final game state with winner info
Console.WriteLine($"\n{game.GetBoardState()}\n");
return 0;

class TickTackToe
{

    public const int MinPosition = 1;
    public const int MaxPosition = 9;

    private readonly Mark[] _board = [
        new(),
        new(),
        new(),
        new(),
        new(),
        new(),
        new(),
        new(),
        new(),
    ];

    /// Attempts to set a mark of specified type at the given position.
    /// Will return false if position is occupied, or position is less
    /// than 1, or greater than 9.
    public bool TrySetMark(int position, Player player)
    {
        if (position < MinPosition || position > MaxPosition)
            return false;

        var index = position - 1;
        if (!_board[index].Empty)
            return false;

        _board[index] = new Mark(player);

        return true;
    }

    /// Returns a displayable form of the board state.
    public string GetBoardState()
    {
        static string GetMarkOrPosition(int position, Mark[] board)
        {
            var mark = board[position];
            if (!mark.Empty)
                return mark.ToString();
            else
                return (position + 1).ToString();
        }

        static bool isNewRow(int position)
        {
            return (position + 1) % 3 == 0;
        }

        static bool notEndOfRows(int position)
        {
            return (position + 1) != MaxPosition;
        }

        string boardString = "|";
        for (int i = 0; i < _board.Length; i++)
        {
            boardString += $" {GetMarkOrPosition(i, _board)} |";
            if (isNewRow(i))
            {
                boardString += "\n";
                if (notEndOfRows(i))
                {
                    boardString += "-------------\n|";
                }
            }
        }
        return boardString;
    }

    public enum FinishedGameState
    {
        XWon,
        OWon,
        CatsGame
    }

    /// Returns whether or not the game is completed
    public FinishedGameState? GetGameFinished()
    {
        static FinishedGameState? GetGameFinishedState(Player player)
        {
            return player switch
            {
                Player.X => FinishedGameState.XWon,
                Player.O => FinishedGameState.OWon,
                _ => throw new InvalidOperationException($"Unknown {nameof(Player)} in {nameof(GetGameFinishedState)}")
            };
        }

        // Define all win patterns
        (int, int, int)[] winPatterns = [
            (0, 1, 2),
            (3, 4, 5),
            (6, 7, 8),
            (0, 3, 6),
            (1, 4, 7),
            (2, 5, 8),
            (0, 4, 8),
            (2, 4, 6)
        ];

        // Match against them
        bool emptySpotExists = false;
        foreach (var pattern in winPatterns)
        {
            var markOne = _board[pattern.Item1];
            var markTwo = _board[pattern.Item2];
            var markThree = _board[pattern.Item3];

            if (markOne.Empty ||
                markTwo.Empty ||
                markThree.Empty)
            {
                emptySpotExists = true;
                continue;
            }

            // If one matches, return who won
            if (markOne.PlayerWhoMarked == markTwo.PlayerWhoMarked && markTwo.PlayerWhoMarked == markThree.PlayerWhoMarked)
            {
                return GetGameFinishedState(markOne.PlayerWhoMarked);
            }
        }

        // None match, but there is still space on the board
        if (emptySpotExists)
            return null;

        // If board is full, and none match, return cats game
        return FinishedGameState.CatsGame;
    }

    public enum Player
    {
        X = 'X',
        O = 'O'
    }

    private readonly struct Mark
    {

        readonly Player? _mark = null;

        public Mark()
        {
        }

        public Mark(Player mark)
        {
            _mark = mark;
        }

        /// Returns the type of the mark if it is not null.
        /// Otherwise, an exception is thrown.
        public readonly Player PlayerWhoMarked
        {
            get
            {
                if (_mark is null)
                    throw new InvalidOperationException($"Cannot access empty {nameof(Mark)} {nameof(PlayerWhoMarked)}");

                return (Player)_mark;
            }
        }

        public readonly bool Empty => _mark is null;

        /// Converts the Mark to a pretty string value.
        /// Returns an empty string when the mark is empty.
        public override string ToString()
        {
            if (_mark is null)
                return "_";

            return _mark switch
            {
                Player.X => "X",
                Player.O => "O",
                _ => throw new InvalidOperationException($"{nameof(Mark)} with invalid {nameof(PlayerWhoMarked)}")
            };
        }

    }

}
