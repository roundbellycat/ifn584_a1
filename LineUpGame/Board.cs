using System;
using System.Collections.Generic;

namespace LineUpGame
{
    public class Board
    {
        private char[,] grid;
        private int rows;
        private int columns;
        private Dictionary<char, int> discCounts;

        public Board(int rows, int columns)
        {
            // tracks board size
            this.rows = rows;
            this.columns = columns;

            // creates board
            grid = new char[rows, columns];
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < columns; c++)
                {
                    grid[r, c] = ' ';
                }
            }

            // setting up the number of discs required per game
            discCounts = new Dictionary<char, int>
            {
                {'@', (rows * columns) / 3}, {'#', (rows * columns) / 3},
                {'B', 2}, {'b', 2},
                {'M', 2}, {'m', 2},
                {'E', 2}, {'e', 2}
            };
        }

        public int GetRows() => rows;
        public int GetColumns() => columns;
        public char[,] GetGrid() => grid;
        public Dictionary<char, int> GetDiscCounts() => discCounts;

        // GETTING DISC POSITION
        public int GetLowestEmpty(int column)
        {
            column--; // converts the number to count from 0 instead of 1

            // checks if valid row
            if (column < 0 || column >= columns)
                return rows;

            // check for empty spot in each row and column
            for (int r = 0; r < rows; r++)
            {
                if (grid[r, column] == ' ')
                    return r;
            }

            return rows;
        }

        // PLACING DISC
        public bool PlaceDisc(int column, char disc, bool simulate = false)
        {
            column--; // converts the number to count from 0 instead of 1

            // checks if valid column
            if (column < 0 || column >= columns)
                return false;

            int row = GetLowestEmpty(column + 1);

            // checks if valid row
            if (row >= rows)
                return false;

            // updating disc count
            if (!simulate)
            {
                if (!discCounts.ContainsKey(disc) || discCounts[disc] <= 0)
                    return false;

                discCounts[disc]--;
            }

            // boring disc
            if (disc is 'B' or 'b')
            {
                for (int r = 0; r < rows; r++)
                {
                    if (grid[r, column] != ' ')
                    {
                        char oldDisc = grid[r, column];

                        // updating disc count
                        if (!simulate && discCounts.ContainsKey(oldDisc))
                            discCounts[oldDisc]++;
                        grid[r, column] = ' ';
                    }
                }

                // place disc
                if (!simulate)
                {
                    grid[0, column] = disc;
                }
                return true;
            }

            // magnetic disc
            else if (disc is 'M' or 'm')
            {
                char player = disc == 'M' ? '@' : '#';  // ordinary disc that belongs to this magnetic disc

                if (!simulate)
                {
                    // place the magnetic disc
                    grid[row, column] = disc;

                    // find the nearest *player's own* ordinary disc below the magnetic disc
                    int nearestRow = -1;
                    int minDistance = int.MaxValue;
                    for (int r = 0; r < row; r++) // only look below the magnetic disc
                    {
                        if (grid[r, column] == player)
                        {
                            int distance = row - r;
                            if (distance < minDistance)
                            {
                                minDistance = distance;
                                nearestRow = r;
                            }
                        }
                    }

                    // if we found a disc to pull up
                    if (nearestRow != -1 && nearestRow + 1 < rows)
                    {
                        // swap the ordinary disc with the one above it
                        char temp = grid[nearestRow + 1, column];
                        grid[nearestRow + 1, column] = player;
                        grid[nearestRow, column] = temp;

                        // convert magnetic disc into player's ordinary disc
                        grid[row, column] = player;
                        if (discCounts.ContainsKey(player))
                            discCounts[player]++;
                    }
                    // else: no disc found -> leave as M/m
                }

                return true;
            }

            // exploding disc
            else if (disc is 'E' or 'e')
            {
                if (!simulate)
                {
                    grid[row, column] = disc;
                    for (int dr = -1; dr <= 1; dr++)
                    {
                        for (int dc = -1; dc <= 1; dc++)
                        {
                            int r = row + dr;
                            int c = column + dc;
                            if (r >= 0 && r < rows && c >= 0 && c < columns && grid[r, c] != ' ')
                            {
                                char oldDisc = grid[r, c];
                                if (discCounts.ContainsKey(oldDisc))
                                    discCounts[oldDisc]++;
                                grid[r, c] = ' ';
                            }
                        }
                    }
                }
                return true;
            }

            else
            {
                if (!simulate)
                {
                    grid[row, column] = disc;
                }
                return true;
            }
        }

        // DISPLAYING BOARD
        public void Display()
        {
            Console.WriteLine();
            Console.Write(" ");
            for (int c = 1; c <= columns; c++)
            {
                Console.Write($" {c}  ");
            }
            Console.WriteLine();

            for (int r = rows - 1; r >= 0; r--)
            {
                Console.Write("|");
                for (int c = 0; c < columns; c++)
                {
                    Console.Write($" {grid[r, c]} |");
                }

                Console.WriteLine();
            }

            Console.WriteLine(new string('-', columns * 4 + 1));
        }

        public void LoadGrid(char[,] newGrid, Dictionary<char, int> newDiscCounts)
        {
            if (newGrid.GetLength(0) != rows || newGrid.GetLength(1) != columns)
                throw new ArgumentException("Grid dimensions do not match");
            grid = (char[,])newGrid.Clone();
            discCounts = new Dictionary<char, int>(newDiscCounts);
        }
    }
}