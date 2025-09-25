using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;

namespace LineUpGame
{
    public class Game
    {
        private Board board;
        private char currentPlayer; // p1 (@) and p2 (#)
        private bool gameOver;
        private int movesMade;
        private int connectN;
        private bool isComputerPlayer2;
        public bool ReturnToMenu { get; private set; } // Flag to signal return to main menu

        public bool IsGameOver => gameOver;

        public Game(int rows, int columns, bool isComputerPlayer2 = false)
        {
            board = new Board(rows, columns);
            currentPlayer = '@';
            gameOver = false;
            movesMade = 0;
            connectN = Math.Max(4, (int)Math.Round(rows * columns * 0.1));
            this.isComputerPlayer2 = isComputerPlayer2;
            ReturnToMenu = false;
        }

        public void Play()
        {
            Console.WriteLine($"\nConnect {connectN} discs to win!");
            while (!gameOver && !ReturnToMenu)
            {
                if (!CanMakeMove())
                {
                    board.Display();
                    Console.WriteLine("Tie!");
                    Console.WriteLine("No more possible moves");
                    gameOver = true;
                    continue;
                }

                board.Display();
                if (currentPlayer == '#' && isComputerPlayer2)
                {
                    Console.WriteLine("Computer's turn (#)");
                    Console.WriteLine($"\nConnect {connectN} discs to win");
                    MakeComputerMove();
                }

                else
                {
                    // display current players turn
                    Console.WriteLine($"\nPlayer {(currentPlayer == '@' ? 1 : 2)}'s turn ({currentPlayer})");
                    Console.WriteLine($"\nConnect {connectN} discs to win");

                    // display current players discs
                    Console.WriteLine($"Available discs: O={board.GetDiscCounts()[currentPlayer]}, " +
                        $"B={board.GetDiscCounts()[currentPlayer == '@' ? 'B' : 'b']}, " +
                        $"M={board.GetDiscCounts()[currentPlayer == '@' ? 'M' : 'm']}, " +
                        $"E={board.GetDiscCounts()[currentPlayer == '@' ? 'E' : 'e']}");

                    // displays instructions
                    Console.WriteLine("\nEnter move (e.g., 'o4' for ordinary in column 4)\n");
                    Console.WriteLine("'help' for options\n");

                    string input = Console.ReadLine()?.Trim().ToLower();
                    HandleInput(input);
                }
            }
        }

        // HANDLING PLAYERS INPUTS
        public void HandleInput(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                Console.WriteLine("Empty input. Please enter a valid move (e.g., 'o2', 'b2', 'm2', 'e4')");
                Console.WriteLine("'help', 'save', 'delete', 'menu', or 'quit'\n");
                return;
            }

            // help
            if (input == "help")
            {
                ShowHelp();
            }

            // save
            else if (input == "save")
            {
                Console.WriteLine("\nEnter name for save:");
                string filename = Console.ReadLine()?.Trim();

                if (!string.IsNullOrEmpty(filename))
                    SaveGame(filename);

                else
                {
                    Console.WriteLine("Invalid file name");
                    Console.WriteLine("Save cancelled");
                }
            }

            // delete
            else if (input == "delete")
            {
                DeleteSaveGame();
            }

            // menu
            else if (input == "menu")
            {
                Console.Clear();
                ReturnToMenu = true;
            }

            // quit
            else if (input == "quit")
            {
                Console.WriteLine("Game ended. Thanks for playing!");
                gameOver = true;
            }

            else if (TryParseMove(input, out char discType, out int column))
            {
                // player chooses an invalid column
                if (column < 1 || column > board.GetColumns())
                {
                    Console.WriteLine($"Invalid column {column}");
                    Console.WriteLine($"Choose between 1 and {board.GetColumns()}\n");
                    return;
                }

                // player chooses an invalid disc
                char disc = GetDiscChar(discType, currentPlayer);
                if (disc == '\0')
                {
                    Console.WriteLine($"Invalid disc type '{discType}'");
                    Console.WriteLine("Choose o, b, m, or e\n");
                    return;
                }

                // player runs out of disc
                var discCounts = board.GetDiscCounts();
                if (discCounts[disc] <= 0)
                {
                    Console.WriteLine($"No {discType} discs remaining for player {(currentPlayer == '@' ? 1 : 2)}\n");
                    return;
                }

                // checking for win
                if (board.PlaceDisc(column, disc))
                {
                    movesMade++;
                    Console.Clear();
                    char opponent = currentPlayer == '@' ? '#' : '@';
                    if (CheckWin(opponent)) // checking opponent in case magnetic discs matches up discs on opponents side
                    {
                        board.Display();
                        Console.WriteLine($"Player {(opponent == '@' ? 1 : 2)} wins!");
                        gameOver = true;
                        return;
                    }

                    // checking current players discs
                    if (CheckWin(currentPlayer))
                    {
                        board.Display();
                        Console.WriteLine($"Player {(currentPlayer == '@' ? 1 : 2)} wins!");
                        gameOver = true;
                        return;
                    }

                    // checking if game is a tie
                    if (!CanMakeMove())
                    {
                        board.Display();
                        Console.WriteLine("Game is a tie!");
                        gameOver = true;
                        return;
                    }

                    currentPlayer = opponent;
                }

                else
                {
                    Console.WriteLine($"Move failed: Cannot place {disc} in column {column}\n");
                }
            }
        }

        private bool TryParseMove(string input, out char discType, out int column)
        {
            discType = '\0';
            column = 0;

            if (string.IsNullOrEmpty(input) || input.Length < 2)
            {
                Console.WriteLine($"\nInvalid move format: '{input}'");
                Console.WriteLine("Expected format: o4, b4, n4, or e4\n");
                return false;
            }

            discType = char.ToUpper(input[0]);
            if (discType is not ('O' or 'B' or 'M' or 'E'))
            {
                Console.WriteLine($"Invalid disc type '{discType}'");
                Console.WriteLine("Choose o, b, m, or e\n");
                return false;
            }

            if (!int.TryParse(input.Substring(1), out column) || column <= 0)
            {
                Console.WriteLine($"Invalid column number in '{input}'");
                Console.WriteLine($"Choose a number between 1 and {board.GetColumns()}\n");
                return false;
            }

            return true;
        }

        private char GetDiscChar(char discType, char player)
        {
            return discType switch
            {
                'O' => player,
                'B' => player == '@' ? 'B' : 'b',
                'M' => player == '@' ? 'M' : 'm',
                'E' => player == '@' ? 'E' : 'e',
                _ => '\0'
            };
        }

        // HELP MENU
        private void ShowHelp()
        {
            Console.WriteLine("\nAvailable commands:");
            Console.WriteLine($"  o1-{board.GetColumns()} : Drop ordinary disc");
            Console.WriteLine($"  b1-{board.GetColumns()} : Drop Boring disc (clears column");
            Console.WriteLine($"  m1-{board.GetColumns()} : Drop Magnetic disc (lifts nearest disc belonging to he player up 1 position and converts to ordinary if lifted)");
            Console.WriteLine($"  e1-{board.GetColumns()} : Drop Exploding disc (destroys surrounding discs and self)");
            Console.WriteLine("  save : Save game to a file");
            Console.WriteLine("  menu : Return to main menu");
            Console.WriteLine("  quit : Exit game");
        }

        // CHECKING WIN
        private bool CheckWin(char playerDisc)
        {
            char[,] grid = board.GetGrid();
            int rows = board.GetRows();
            int columns = board.GetColumns();
            char[] playerSymbols = playerDisc == '@' ? new[] { '@', 'B', 'E' } : new[] { '#', 'b', 'e' };

            // horizontal
            for (int row = 0; row < rows; row++)
            {
                for (int col = 0; col <= columns - connectN; col++)
                {
                    bool win = true;
                    for (int i = 0; i < connectN; i++)
                    {
                        if (!playerSymbols.Contains(grid[row, col + i]))
                        {
                            win = false;
                            break;
                        }
                    }

                    if (win)
                    {
                        return true;
                    }
                }
            }

            // vertical
            for (int row = 0; row <= rows - connectN; row++)
            {
                for (int col = 0; col < columns; col++)
                {
                    bool win = true;
                    for (int i = 0; i < connectN; i++)
                    {
                        if (!playerSymbols.Contains(grid[row + i, col]))
                        {
                            win = false;
                            break;
                        }
                    }

                    if (win)
                    {
                        return true;
                    }
                }
            }

            // diagonal bottom left to top right
            for (int row = 0; row <= rows - connectN; row++)
            {
                for (int col = 0; col <= columns - connectN; col++)
                {
                    bool win = true;
                    for (int i = 0; i < connectN; i++)
                    {
                        if (!playerSymbols.Contains(grid[row + i, col + i]))
                        {
                            win = false;
                            break;
                        }
                    }

                    if (win)
                    {
                        return true;
                    }
                }
            }

            // diagonal top left to bottom right
            for (int row = connectN - 1; row < rows; row++)
            {
                for (int col = 0; col <= columns - connectN; col++)
                {
                    bool win = true;
                    for (int i = 0; i < connectN; i++)
                    {
                        if (!playerSymbols.Contains(grid[row - i, col + i]))
                        {
                            win = false;
                            break;
                        }
                    }

                    if (win)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private bool CanMakeMove()
        {
            var counts = board.GetDiscCounts();
            char o = currentPlayer;
            char b = currentPlayer == '@' ? 'B' : 'b';
            char m = currentPlayer == '@' ? 'M' : 'm';
            char e = currentPlayer == '@' ? 'E' : 'e';

            int totalDiscs = counts[o] + counts[b] + counts[m] + counts[e];
            if (totalDiscs == 0)
            {
                return false;
            }

            for (int c = 0; c < board.GetColumns(); c++)
            {
                if (board.GetLowestEmpty(c) < board.GetRows())
                {
                    return true;
                }
            }

            return false;
        }

        // HUMAN VS COMPUTER - MAKING COMPUTER MOVE
        private void MakeComputerMove()
        {
            var counts = board.GetDiscCounts();
            char ordinary = currentPlayer;
            char boring = currentPlayer == '@' ? 'B' : 'b';
            char magnetic = currentPlayer == '@' ? 'M' : 'm';
            char exploding = currentPlayer == '@' ? 'E' : 'e';

            List<(char disc, int col, char inputDisc)> possibleMoves = new();
            for (int col = 0; col < board.GetColumns(); col++)
            {
                if (board.GetLowestEmpty(col) < board.GetRows())
                {
                    if (counts[ordinary] > 0) possibleMoves.Add((ordinary, col + 1, 'O'));
                    if (counts[boring] > 0) possibleMoves.Add((boring, col + 1, 'B'));
                    if (counts[magnetic] > 0) possibleMoves.Add((magnetic, col + 1, 'M'));
                    if (counts[exploding] > 0) possibleMoves.Add((exploding, col + 1, 'E'));
                }
            }

            if (possibleMoves.Count == 0)
            {
                Console.WriteLine("Tie!");
                Console.WriteLine("No valid moves available for computer");
                gameOver = true;
                return;
            }

            // try winning move
            foreach (var (disc, col, inputDisc) in possibleMoves)
            {
                char[,] backupGrid = (char[,])board.GetGrid().Clone();
                Dictionary<char, int> backupCounts = new(counts);

                if (board.PlaceDisc(col, disc, true))
                {
                    if (CheckWin(currentPlayer))
                    {
                        Console.WriteLine($"{inputDisc}{col}");
                        board.PlaceDisc(col, disc);
                        movesMade++;
                        Console.WriteLine($"Player {(currentPlayer == '@' ? 1 : 2)} wins!");
                        gameOver = true;
                        return;
                    }
                    board.LoadGrid(backupGrid, backupCounts);
                }
            }

            // try blocking opponent's win
            char opponent = currentPlayer == '@' ? '#' : '@';
            foreach (var (disc, col, inputDisc) in possibleMoves)
            {
                char[,] backupGrid = (char[,])board.GetGrid().Clone();
                Dictionary<char, int> backupCounts = new(counts);

                if (board.PlaceDisc(col, disc, true))
                {
                    for (int oppCol = 0; oppCol < board.GetColumns(); oppCol++)
                    {
                        if (board.GetLowestEmpty(oppCol) < board.GetRows())
                        {
                            char[,] oppBackupGrid = (char[,])board.GetGrid().Clone();
                            Dictionary<char, int> oppBackupCounts = new(counts);
                            if (board.PlaceDisc(oppCol + 1, opponent, true))
                            {
                                if (CheckWin(opponent))
                                {
                                    board.LoadGrid(backupGrid, backupCounts);
                                    Console.WriteLine($"{inputDisc}{col}");
                                    board.PlaceDisc(col, disc);
                                    movesMade++;
                                    if (CheckWin(opponent))
                                    {
                                        Console.WriteLine($"Player {(opponent == '@' ? 1 : 2)} wins!");
                                        gameOver = true;
                                        return;
                                    }

                                    if (CheckWin(currentPlayer))
                                    {
                                        Console.WriteLine($"Player {(currentPlayer == '@' ? 1 : 2)} wins!");
                                        gameOver = true;
                                        return;
                                    }

                                    if (!CanMakeMove())
                                    {
                                        Console.WriteLine("Tie!");
                                        gameOver = true;
                                        return;
                                    }

                                    currentPlayer = opponent;
                                    return;
                                }
                                board.LoadGrid(oppBackupGrid, oppBackupCounts);
                            }
                        }
                    }
                    board.LoadGrid(backupGrid, backupCounts);
                }
            }

            // random move
            Random rnd = new Random();
            var (selectedDisc, selectedCol, selectedInputDisc) = possibleMoves[rnd.Next(possibleMoves.Count)];
            Console.WriteLine($"{selectedInputDisc}{selectedCol}");
            board.PlaceDisc(selectedCol, selectedDisc);
            movesMade++;

            if (CheckWin(opponent))
            {
                Console.WriteLine($"Player {(opponent == '@' ? 1 : 2)} wins!");
                gameOver = true;
                return;
            }

            if (CheckWin(currentPlayer))
            {
                Console.WriteLine($"Player {(currentPlayer == '@' ? 1 : 2)} wins!");
                gameOver = true;
                return;
            }

            if (!CanMakeMove())
            {
                Console.WriteLine("Game is a tie!");
                gameOver = true;
                return;
            }

            currentPlayer = opponent;
        }

        // SAVING GAME
        private void SaveGame(string filename)
        {
            try
            {
                string saveDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Saves");
                string sanitizedFilename = SanitizeFilename(filename);

                if (string.IsNullOrEmpty(sanitizedFilename))
                {
                    Console.WriteLine("Invalid file name\n");
                    Console.WriteLine("Save cancelled\n");
                    return;
                }

                string fullPath = Path.Combine(saveDir, sanitizedFilename);
                Directory.CreateDirectory(saveDir); // making sure saves exists
                using StreamWriter writer = new(fullPath);
                writer.WriteLine($"{board.GetRows()},{board.GetColumns()},{currentPlayer},{movesMade},{isComputerPlayer2}");
                foreach (var pair in board.GetDiscCounts())
                {
                    writer.WriteLine($"{pair.Key},{pair.Value}");
                }

                char[,] grid = board.GetGrid();
                for (int row = 0; row < board.GetRows(); row++)
                {
                    for (int col = 0; col < board.GetColumns(); col++)
                    {
                        writer.Write(grid[row, col]);
                    }
                    writer.WriteLine();
                }

                Console.WriteLine("\nGame saved");
            }

            catch (Exception ex)
            {
                Console.WriteLine($"Error saving game: {ex.Message}");
            }
        }

        // DELETING SAVE
        private void DeleteSaveGame()
        {
            try
            {
                string saveDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Saves");
                string altSaveDir = Path.Combine(Directory.GetCurrentDirectory(), "Saves");

                Console.WriteLine($"Debug: Checking save directory {saveDir}");
                Console.WriteLine($"Debug: Alternative save directory {altSaveDir}");
                string[] saveFiles = GetSaveFiles(saveDir, altSaveDir);
                Console.WriteLine($"Debug: Found {saveFiles.Length} save files\n");

                if (saveFiles.Length > 0)
                {
                    Console.WriteLine("Debug: Save files found:\n");
                    for (int i = 0; i < saveFiles.Length; i++)
                    {
                        Console.WriteLine($"  {i + 1}. {saveFiles[i]}");
                    }
                }

                else
                {
                    Console.WriteLine($"Debug: No save files found in {saveDir} or {altSaveDir}");
                }

                if (saveFiles.Length == 0)
                {
                    Console.WriteLine("No saved games found");
                    return;
                }

                Console.WriteLine("Available save files:");
                for (int i = 0; i < saveFiles.Length; i++)
                {
                    Console.WriteLine($"{i + 1}. {Path.GetFileName(saveFiles[i])}");
                }
                Console.WriteLine("Enter the number of the file to delete, or 'cancel' to abort:");
                string input = Console.ReadLine()?.Trim();

                if (input.ToLower() == "cancel")
                {
                    Console.WriteLine("Delete cancelled");
                    return;
                }

                if (int.TryParse(input, out int index) && index >= 1 && index <= saveFiles.Length)
                {
                    string fileToDelete = saveFiles[index - 1];
                    File.Delete(fileToDelete);
                    Console.WriteLine($"Saved game {Path.GetFileName(fileToDelete)} deleted");
                }

                else
                {
                    Console.WriteLine("Invalid selection");
                    Console.WriteLine("Delete cancelled");
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting save file: {ex.Message}");
            }
        }

        // LOADING SAVE
        public static Game LoadGame(string filename)
        {
            string saveDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Saves");
            string sanitizedFilename = SanitizeFilename(filename);

            if (string.IsNullOrEmpty(sanitizedFilename))
            {
                Console.WriteLine("Invalid file name. Starting a new game...");
                return null;
            }

            string fullPath = Path.Combine(saveDir, sanitizedFilename);
            Console.WriteLine($"Debug: Attempting to load {fullPath}");
            if (!File.Exists(fullPath))
            {
                Console.WriteLine($"No saved game found at {fullPath}. Starting a new game...");
                return null;
            }

            try
            {
                using StreamReader reader = new(fullPath);
                string[] header = reader.ReadLine()?.Split(',');
                if (header == null || header.Length < 5)
                    throw new FormatException("Invalid save file header.");
                int rows = int.Parse(header[0]);
                int columns = int.Parse(header[1]);
                char currentPlayer = header[2][0];
                int movesMade = int.Parse(header[3]);
                bool isComputerPlayer2 = bool.Parse(header[4]);

                var discCounts = new Dictionary<char, int>();
                for (int i = 0; i < 8; i++)
                {
                    string[] disc = reader.ReadLine()?.Split(',');
                    if (disc == null || disc.Length < 2)
                        throw new FormatException("Invalid disc count format in save file.");
                    discCounts[disc[0][0]] = int.Parse(disc[1]);
                }

                char[,] grid = new char[rows, columns];
                for (int row = 0; row < rows; row++)
                {
                    string line = reader.ReadLine();
                    if (line == null || line.Length < columns)
                        throw new FormatException("Invalid grid format in save file.");
                    for (int col = 0; col < columns; col++)
                    {
                        grid[row, col] = line[col];
                    }
                }

                Game game = new(rows, columns, isComputerPlayer2);
                game.board.LoadGrid(grid, discCounts);
                game.currentPlayer = currentPlayer;
                game.movesMade = movesMade;
                return game;
            }

            catch (Exception ex)
            {
                Console.WriteLine($"Error loading game: {ex.Message}. Starting a new game...");
                return null;
            }
        }

        private static string SanitizeFilename(string filename)
        {
            if (string.IsNullOrWhiteSpace(filename))
                return null;
            string sanitized = Path.GetFileName(filename);
            sanitized = string.Concat(sanitized.Split(Path.GetInvalidFileNameChars()));
            if (!sanitized.EndsWith(".save", StringComparison.OrdinalIgnoreCase))
                sanitized += ".save";
            return sanitized;
        }

        private static string[] GetSaveFiles(string primaryDir, string altDir)
        {
            string[] primaryFiles = Array.Empty<string>();
            string[] altFiles = Array.Empty<string>();
            try
            {
                if (Directory.Exists(primaryDir))
                    primaryFiles = Directory.GetFiles(primaryDir, "*.save");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Debug: Error accessing primary directory {primaryDir}: {ex.Message}");
            }
            try
            {
                if (Directory.Exists(altDir))
                    altFiles = Directory.GetFiles(altDir, "*.save");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Debug: Error accessing alternative directory {altDir}: {ex.Message}");
            }
            return primaryFiles.Concat(altFiles).Distinct().ToArray();
        }
    }
}