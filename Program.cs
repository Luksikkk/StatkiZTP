// plansza

class Position
{
    private int x;
    private int y;

    public int GetX() { return 0; }
    public int GetY() { return 0; }
}

class Cell
{
    private Position position;
    private bool hit;
    private bool hasShip;

    public void MarkHit() { }
    public bool IsHit() { return false; }
    public bool HasShip() { return false; }
    public Position GetPosition() { return null; }
}

class Ship
{
    private List<Cell> cells;

    public bool IsSunk() { return false; }
    public List<Cell> GetCells() { return null; }
}

class Fleet
{
    private List<Ship> ships;

    public void AddShip(Ship ship) { }
    public bool IsAllSunk() { return false; }
    public Ship FindShipAt(Position position) { return null; }
    public List<Ship> GetShips() { return null; }
}

class Board
{
    private Cell[][] cells;
    private int size;

    public Cell GetCell(Position position) { return null; }
    public int GetSize() { return 0; }
    public bool IsValidPosition(Position position) { return false; }
    public bool Shoot(Position position) { return false; }
}

// gracze

enum Difficulty
{
    Easy,
    Hard
}

abstract class Player
{
    private string name;
    private Board board;
    private Fleet fleet;

    public abstract Position MakeMove(Board enemyBoard);
    public abstract void PlaceShips(Board board);
    public string GetName() { return null; }
    public Board GetBoard() { return null; }
    public Fleet GetFleet() { return null; }
}

class HumanPlayer : Player
{
    public override Position MakeMove(Board enemyBoard) { return null; }
    public override void PlaceShips(Board board) { }
}

abstract class ComputerPlayer : Player
{
    public override void PlaceShips(Board board) { }
    protected List<Position> GetUnshotPositions(Board enemyBoard) { return null; }
}

class EasyComputerPlayer : ComputerPlayer
{
    public override Position MakeMove(Board enemyBoard) { return null; }
}

class HardComputerPlayer : ComputerPlayer
{
    private Position lastHit;

    public override Position MakeMove(Board enemyBoard) { return null; }
}

abstract class PlayerFactory
{
    public abstract Player CreatePlayer(string name);
}

class HumanPlayerFactory : PlayerFactory
{
    public override Player CreatePlayer(string name) { return null; }
}

class ComputerPlayerFactory : PlayerFactory
{
    private Difficulty difficulty;

    public override Player CreatePlayer(string name) { return null; }
}

// ustawienia

enum GameMode
{
    PlayerVsPlayer,
    PlayerVsComputer,
    ComputerVsComputer
}

class GameSettings
{
    private int boardSize;
    private GameMode gameMode;
    private bool extraShotOnHit;

    public int GetBoardSize() { return 0; }
    public GameMode GetGameMode() { return GameMode.PlayerVsPlayer; }
    public bool IsExtraShotOnHit() { return false; }
}

// fazy gry

interface IGameState
{
    void Handle(Game game);
}

class PlacingShipsState : IGameState
{
    public void Handle(Game game) { }
}

class PlayerTurnState : IGameState
{
    public void Handle(Game game) { }
    private bool ShouldSwitchPlayer(Game game, bool hit) { return false; }
}

class GameOverState : IGameState
{
    private Player winner;

    public void Handle(Game game) { }
    public Player GetWinner() { return null; }
}

class Game
{
    private IGameState currentState;
    private List<Player> players;
    private int currentPlayerIndex;
    private GameSettings settings;
    private GameSubject subject;

    public void SetState(IGameState state) { }
    public Player GetCurrentPlayer() { return null; }
    public Player GetOpponent() { return null; }
    public GameSettings GetSettings() { return null; }
    public GameSubject GetSubject() { return null; }
    public void SwitchPlayer() { }
    public void Play() { }
}

// powiadomienia

interface IGameObserver
{
    void OnShot(Position position, bool hit);
    void OnShipDestroyed(Ship ship);
    void OnGameOver(Player winner);
}

class GameSubject
{
    private List<IGameObserver> observers;

    public void AddObserver(IGameObserver observer) { }
    public void RemoveObserver(IGameObserver observer) { }
    public void NotifyShot(Position position, bool hit) { }
    public void NotifyShipDestroyed(Ship ship) { }
    public void NotifyGameOver(Player winner) { }
}

class StatisticsObserver : IGameObserver
{
    public void OnShot(Position position, bool hit) { }
    public void OnShipDestroyed(Ship ship) { }
    public void OnGameOver(Player winner) { }
}

class HistoryObserver : IGameObserver
{
    public void OnShot(Position position, bool hit) { }
    public void OnShipDestroyed(Ship ship) { }
    public void OnGameOver(Player winner) { }
}

class PlayerProfile
{
    private string nick;
    private int gamesWon;
    private int gamesLost;
}

class GameHistory
{
    private string filePath;

    public void AddGame(GameRecord record) { }
    public void PrintHistory() { }
}

class GameRecord
{
    private string player1;
    private string player2;
    private string winner;
    private DateTime date;

    public override string ToString() { return null; }
}

// main

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("STATKI ");
        Console.WriteLine("Wybierz tryb gry: ");
        Console.WriteLine("1. Gracz vs Gracz");
        Console.WriteLine("2. Gracz vs Komputer");
        Console.WriteLine("3. Komputer vs Komputer");
        Console.WriteLine("4. Historia gier");
        Console.WriteLine("0. Wyjscie");
        Console.WriteLine("Twój wybór: ");
    }
}