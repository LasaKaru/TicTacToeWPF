using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicTacToeWPF.Models
{
    public class Board
    {
        // The game board, 3x3 grid of CellState
        public CellState[,] Grid { get; set; } = new CellState[3, 3];

        // Constructor to initialize an empty board
        public Board()
        {
            Reset();
        }

        public void Reset()
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    Grid[i, j] = CellState.Empty;
                }
            }
        }

        // Apply a move to the board
        public bool TryMakeMove(Move move, CellState playerMark)
        {
            if (Grid[move.Row, move.Col] == CellState.Empty)
            {
                Grid[move.Row, move.Col] = playerMark;
                return true;
            }
            return false;
        }

        // Check if a player has won
        public CellState CheckWinner()
        {
            // Check rows, columns, and diagonals for a win
            for (int i = 0; i < 3; i++)
            {
                // Check rows
                if (Grid[i, 0] != CellState.Empty && Grid[i, 0] == Grid[i, 1] && Grid[i, 1] == Grid[i, 2])
                    return Grid[i, 0];
                // Check columns
                if (Grid[0, i] != CellState.Empty && Grid[0, i] == Grid[1, i] && Grid[1, i] == Grid[2, i])
                    return Grid[0, i];
            }

            // Check diagonals
            if (Grid[0, 0] != CellState.Empty && Grid[0, 0] == Grid[1, 1] && Grid[1, 1] == Grid[2, 2])
                return Grid[0, 0];
            if (Grid[0, 2] != CellState.Empty && Grid[0, 2] == Grid[1, 1] && Grid[1, 1] == Grid[2, 0])
                return Grid[0, 2];

            // Check for a tie (if no winner and no empty cells)
            if (GetAvailableMoves().Count == 0)
                return CellState.Empty; // Use Empty to signal a tie

            return CellState.Empty; // Game is ongoing
        }

        // Get a list of all available (empty) moves
        public List<Move> GetAvailableMoves()
        {
            var moves = new List<Move>();
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (Grid[i, j] == CellState.Empty)
                    {
                        moves.Add(new Move(i, j));
                    }
                }
            }
            return moves;
        }

        // Creates a deep copy of the board for Minimax recursion
        public Board Clone()
        {
            var newBoard = new Board();
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    newBoard.Grid[i, j] = this.Grid[i, j];
                }
            }
            return newBoard;
        }
    }
}
