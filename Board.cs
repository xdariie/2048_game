using System;
using System.Collections.Generic;
using Raylib_cs;
using static Raylib_cs.Raylib;

namespace _2048
{
    public enum Direction { Left, Right, Up, Down }

    public class Board
    {
        readonly int size;
        readonly int[,] grid;
        readonly Random rng = new Random();

        public Board(int size)
        {
            this.size = size;
            grid = new int[size, size];
        }

        public void Clear()
        {
            for (int r = 0; r < size; r++)
                for (int c = 0; c < size; c++)
                    grid[r, c] = 0;
        }

        public bool HasTileAtLeast(int value)
        {
            for (int r = 0; r < size; r++)
                for (int c = 0; c < size; c++)
                    if (grid[r, c] >= value) return true;

            return false;
        }

       

        public void SpawnRandomTile()
        {
            List<(int r, int c)> empty = new List<(int r, int c)>();
            for (int r = 0; r < size; r++)
                for (int c = 0; c < size; c++)
                    if (grid[r, c] == 0) empty.Add((r, c)); //collecting all empty cells

            if (empty.Count == 0) return; //no free cells

            var pos = empty[rng.Next(empty.Count)]; //choosing random empty cell
            int value = (rng.Next(10) == 0) ? 4 : 2; //10% chance for 4, the rest for 2
            grid[pos.r, pos.c] = value;
        }

        public bool Move(Direction dir, out int scoreGained)
        {
            scoreGained = 0;
            bool changed = false;

            for (int i = 0; i < size; i++)
            {
                int[] line = new int[size];

                for (int j = 0; j < size; j++)
                {
                    (int r, int c) = MapIndex(dir, i, j);
                    line[j] = grid[r, c];
                }

                int gained;
                int[] newLine = SlideAndMerge(line, out gained);
                scoreGained += gained;

                for (int j = 0; j < size; j++)
                {
                    (int r, int c) = MapIndex(dir, i, j);
                    if (grid[r, c] != newLine[j]) changed = true;
                    grid[r, c] = newLine[j];
                }
            }

            return changed;
        }

        (int r, int c) MapIndex(Direction dir, int i, int j)
        {
            switch (dir)
            {
                case Direction.Left:
                    return (i, j);

                case Direction.Right:
                    return (i, size - 1 - j); //treating as reversed left

                case Direction.Up:
                    return (j, i); //treating column as row

                case Direction.Down:
                    return (size - 1 - j, i); //treating column as reversed row

                default:
                    return (i, j);
            }
        }

        int[] SlideAndMerge(int[] line, out int gained)
        {
            gained = 0;

            List<int> nonZero = new List<int>(size);
            for (int i = 0; i < size; i++)
                if (line[i] != 0) nonZero.Add(line[i]); //removing zeros from the line

            List<int> result = new List<int>(size);
            int k = 0;
            while (k < nonZero.Count)
            {
                if (k + 1 < nonZero.Count && nonZero[k] == nonZero[k + 1]) //checking if the neihbor numbers are equal
                {
                    int merged = nonZero[k] * 2;
                    gained += merged;
                    result.Add(merged);
                    k += 2;
                }
                else
                {
                    result.Add(nonZero[k]);
                    k += 1;
                }
            }

            while (result.Count < size) //filling with zeroes
                result.Add(0);

            return result.ToArray();
        }

        public void Draw(int startX, int startY)
        {
            int boardPx = size * Game.TileSize + (size - 1) * Game.TileSpacing;

            DrawRectangle(startX - 10, startY - 10, boardPx + 20, boardPx + 20, Colors.BoardPink);

            for (int r = 0; r < size; r++)
            {
                for (int c = 0; c < size; c++)
                {
                    int x = startX + c * (Game.TileSize + Game.TileSpacing);
                    int y = startY + r * (Game.TileSize + Game.TileSpacing);

                    int value = grid[r, c];

                    Color tileColor = Colors.TileFor(value);
                    DrawRectangleRounded(new Rectangle(x, y, Game.TileSize, Game.TileSize), 0.18f, 10, tileColor);

                    if (value != 0)
                    {
                        string text = value.ToString();
                        int fontSize = (value < 100) ? 36 : (value < 1000 ? 30 : 24);

                        int textWidth = MeasureText(text, fontSize);
                        int tx = x + (Game.TileSize - textWidth) / 2;
                        int ty = y + (Game.TileSize - fontSize) / 2;

                        DrawText(text, tx, ty, fontSize, Colors.NumberFor(value));
                    }
                }
            }
        }

       
        public bool HasAnyMove()
        {
        
            for (int r = 0; r < size; r++)
                for (int c = 0; c < size; c++)
                    if (grid[r, c] == 0) //checking for empty tiles
                        return true;

            for (int r = 0; r < size; r++)
            {
                for (int c = 0; c < size; c++) //checking for possible merges
                {
                    int v = grid[r, c];
                    if (r + 1 < size && grid[r + 1, c] == v) return true;
                    if (c + 1 < size && grid[r, c + 1] == v) return true;
                }
            }

            return false;
        }

    }
}
