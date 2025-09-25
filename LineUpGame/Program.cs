using System;
using System.IO;
using System.Linq;

namespace LineUpGame
{
    class Program
    {
        static void Main(string[] args)
        {
            if (args.Length > 0)
            {
                Console.WriteLine($"Processing {args.Length} command-line moves: {string.Join(", ", args)}");
                Game game = new Game(6, 7);
                foreach (string move in args)
                {
                    Console.WriteLine($"Attempting move: {move}");
                    try
                    {
                        game.HandleInput(move);
                        if (game.IsGameOver)
                        {
                            break;
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error processing move '{move}': {ex.Message}");
                    }
                }

                if (!game.IsGameOver)
                {
                    game.Play();
                }
                return;
            }

            // welcome message
            Console.WriteLine("Welcome to LineUp!\n");
            while (true)
            {
                Game game = StartGame();

                if (game == null) // user chose quit
                    break;
                game.Play();

                if (game.IsGameOver)
                    break; // exit if game ends normally (win/tie/quit)
            }
        }

        // STARTING GAME
        static Game StartGame()
        {
            string saveDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Saves");
            string altSaveDir = Path.Combine(Directory.GetCurrentDirectory(), "Saves");

            while (true)
            {
                Console.WriteLine("Main menu:");
                Console.WriteLine("1. New game");
                Console.WriteLine("2. Save options");
                Console.WriteLine("3. Quit");

                Console.WriteLine("\nEnter choice (1-3):");

                string choice = Console.ReadLine()?.Trim();

                if (choice == "1")
                {
                    return CreateNewGame();
                }

                else if (choice == "2")
                {
                    while (true)
                    {
                        Console.Clear();

                        Console.WriteLine("Save options:");
                        Console.WriteLine("1. Load a save");
                        Console.WriteLine("2. Delete a save");
                        Console.WriteLine("3. Back to main menu");

                        Console.WriteLine("\nEnter choice (1-3):");

                        string saveChoice = Console.ReadLine()?.Trim();

                        // load a save
                        if (saveChoice == "1")
                        {
                            Console.Clear();
                            try
                            {
                                Directory.CreateDirectory(saveDir);
                                string[] saveFiles = GetSaveFiles(saveDir, altSaveDir);

                                if (saveFiles.Length == 0)
                                {
                                    Console.WriteLine("\nNo saved games found\n");
                                    Console.WriteLine("'return' to return to save options:");
                                    while (true)
                                    {
                                        string? returnInput = Console.ReadLine();
                                        if (string.IsNullOrEmpty(returnInput) || returnInput.Trim().ToLower() != "return")
                                        {
                                            Console.WriteLine("\nInvalid input");
                                            Console.WriteLine("Please type 'return'");
                                            continue;
                                        }

                                        break;
                                    }

                                    continue;
                                }

                                Console.WriteLine($"Found {saveFiles.Length} save file(s):");
                                for (int i = 0; i < saveFiles.Length; i++)
                                {
                                    Console.WriteLine($"{i + 1}. {Path.GetFileName(saveFiles[i])}");
                                }

                                Console.WriteLine("\nEnter the number of the file to load, or 'cancel' to abort:");
                                string input = Console.ReadLine()?.Trim();
                                if (input.ToLower() == "cancel")
                                {
                                    Console.WriteLine("Load cancelled");
                                    continue;
                                }

                                if (int.TryParse(input, out int index) && index >= 1 && index <= saveFiles.Length)
                                {
                                    string filename = saveFiles[index - 1];
                                    Console.WriteLine($"Attempting to load {Path.GetFileName(filename)}");
                                    Game game = Game.LoadGame(filename);
                                    if (game != null)
                                        return game;
                                    Console.WriteLine("Failed to load game");
                                }

                                else
                                {
                                    Console.WriteLine("Invalid selection");
                                    Console.WriteLine("Load cancelled");
                                }

                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"Error accessing save files: {ex.Message}");
                            }
                        }

                        // delete a save
                        else if (saveChoice == "2")
                        {
                            Console.Clear();
                            try
                            {
                                Directory.CreateDirectory(saveDir);
                                string[] saveFiles = GetSaveFiles(saveDir, altSaveDir);

                                if (saveFiles.Length == 0)
                                {
                                    Console.WriteLine("\nNo saved games found\n");
                                    Console.WriteLine("'return' to return to save options:");
                                    while (true)
                                    {
                                        string? returnInput = Console.ReadLine();
                                        if (string.IsNullOrEmpty(returnInput) || returnInput.Trim().ToLower() != "return")
                                        {
                                            Console.WriteLine("\nInvalid input");
                                            Console.WriteLine("Please type 'return'");
                                            continue;
                                        }
                                        break;
                                    }
                                    continue;
                                }

                                Console.WriteLine($"Found {saveFiles.Length} save file(s):");
                                for (int i = 0; i < saveFiles.Length; i++)
                                {
                                    Console.WriteLine($"{i + 1}. {Path.GetFileName(saveFiles[i])}");
                                }

                                Console.WriteLine("\nEnter the number of the file to delete, or 'cancel' to abort:");
                                string? input = Console.ReadLine();
                                if (string.IsNullOrEmpty(input) || input.Trim().ToLower() == "cancel")
                                {
                                    Console.WriteLine("Delete cancelled");
                                    continue;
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

                        // back to main menu
                        else if (saveChoice == "3")
                        {
                            Console.Clear();
                            break;
                        }

                        else
                        {
                            Console.WriteLine("Please enter '1', '2', or '3'");
                        }
                    }
                }

                // quit
                else if (choice == "3")
                {
                    Console.WriteLine("Exiting game");
                    Console.WriteLine("Thanks for playing!");
                    return null;
                }

                else
                {
                    Console.WriteLine("Please enter '1', '2', or '3'");
                }
            }
        }

        // GETTING SAVES
        private static string[] GetSaveFiles(string primaryDir, string altDir)
        {
            string[] saveFiles = Array.Empty<string>();
            try
            {
                // check primary directory
                if (Directory.Exists(primaryDir))
                {
                    saveFiles = Directory.GetFiles(primaryDir, "*.save");

                }

                // check alternative directory if no files found in primary
                if (saveFiles.Length == 0 && Directory.Exists(altDir))
                {
                    saveFiles = Directory.GetFiles(altDir, "*.save");
                }
                else if (!Directory.Exists(altDir))
                {
                    Console.WriteLine($"Debug: Alternative directory {altDir} does not exist");
                }
            }

            catch (Exception ex)
            {
                Console.WriteLine($"Debug: Error accessing save directories: {ex.Message}");
            }

            return saveFiles;
        }

        // CREATE NEW GAME
        static Game CreateNewGame()
        {
            // asking player what board size they want
            int rows, columns;
            while (true)
            {
                Console.WriteLine("\nEnter number of rows (minimum 6):");
                if (int.TryParse(Console.ReadLine(), out rows) && rows >= 6)
                    break;
                Console.WriteLine("\nPlease enter a number 6 or higher");
            }

            while (true)
            {
                Console.WriteLine("\nEnter number of columns (minimum 7):");
                if (int.TryParse(Console.ReadLine(), out columns) && columns >= 7)
                    break;
                Console.WriteLine("\nPlease enter a number 7 or higher");
            }

            // game mode hvh or hvc
            bool isComputerPlayer2;
            while (true)
            {
                Console.WriteLine("\nChoose game mode:");
                Console.WriteLine("1. human vs human");
                Console.WriteLine("2. human vs computer");

                string mode = Console.ReadLine()?.Trim();

                if (mode == "1")
                {
                    isComputerPlayer2 = false;
                    break;
                }

                else if (mode == "2")
                {
                    isComputerPlayer2 = true;
                    break;
                }

                Console.WriteLine("Please enter '1' or '2'");
            }

            Console.Clear();

            Console.WriteLine($"\nStarting a new game with a {rows}x{columns} grid in {(isComputerPlayer2 ? "human vs computer" : "human vs human")} mode...");
            return new Game(rows, columns, isComputerPlayer2);
        }
    }
}