Game game = new();
game.Loop();

public class GameBoard
{
  public bool[,] Board { get; } = {
    {false, false, true, false},
    {false, false, false, false,},
    {false, false, false ,false},
    {false, false, false, false}
  };
}

public class Player
{
  public int Row {get; private set;} = 0;
  public int Column {get; private set;} = 0;

  public void Move(string move)
  {
    switch (move)
    {
      case "move north":
        if (Row - 1 < 0)
        {
          Console.WriteLine("Cannot move further north");
          return;
        }
        Row--;
        break;
      case "move south":
        if (Row + 1 > 3)
        {
          Console.WriteLine("Cannot move further south");
          return;
        }
        Row++;
        break;
      case "move east":
       if (Column + 1 > 3)
        {
          Console.WriteLine("Cannot move further east");
          return;
        }
        Column++;
        break;
      case "move west":
        if (Column - 1 < 0)
        {
          Console.WriteLine("Cannot move further west");
          return;
        }
        Column--;
        break;
      default:
        Console.WriteLine("Move is invalid");
        break;
    }
  }
}

public class Game()
{
  public GameBoard GameBoard {get;} = new GameBoard();
  public Player Player {get;} = new Player();
  public bool FountainEnabled = false;

  public void Loop()
  {
    while (!DetectWin())
    {
      Console.WriteLine("-----------------------------------------");
      Console.WriteLine($"You are in the room at ({Player.Row}, {Player.Column}).");
      HandleFlavorText();
      Console.Write("What do you want to do? ");
      string choice = Console.ReadLine() ?? "Input cannot be null";
      if (choice == "enable fountain")
      {
        TryEnableFountain();
        continue;
      }
      Player.Move(choice);
    }
    Console.WriteLine("The Fountain of Objects has been reactivated, and you have escaped with your life!");
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("You win!");
  }

  private void TryEnableFountain()
  {
    if (FountainEnabled)
    {
      Console.WriteLine("The Foutain of Objects has already been reactivated! Make your escape!");
    }
    else if (GameBoard.Board[Player.Row, Player.Column] == true)
    {
      FountainEnabled = true;
    }
    else
    {
      Console.WriteLine("The Fountain of objects is not in this room.");
    }
  }
  private void HandleFlavorText()
  {
    if (Player.Row == 0 && Player.Column == 0 && !FountainEnabled)
    {
      Console.ForegroundColor = ConsoleColor.Yellow;
      Console.WriteLine("You see light coming from the cavern entrance.");
      Console.ResetColor();
    }
    else if (Player.Row == 0 && Player.Column == 2 && !FountainEnabled)
    {
      Console.ForegroundColor = ConsoleColor.Blue;
      Console.WriteLine("You hear water dripping in this room. The Fountain of Objects is here!");
      Console.ResetColor();
    }
    else if (Player.Row == 0 && Player.Column == 2 && FountainEnabled)
    {
      Console.ForegroundColor = ConsoleColor.DarkMagenta;
      Console.WriteLine("You hear the rushing waters from the Fountain of Objects. It has been reactivated!");
      Console.ResetColor();
    }
  }
  private bool DetectWin()
  {
    if (Player.Row == 0 && Player.Column == 0 && FountainEnabled)
    {
      return true;
    }
    return false;
  }
}

