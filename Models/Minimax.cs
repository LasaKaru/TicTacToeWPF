using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicTacToeWPF.Models
{
    public static class Minimax
    {
        private static readonly CellState AI_MARK = CellState.O;
        private static readonly CellState HUMAN_MARK = CellState.X;

        // Evaluation function for a terminal state
        private static int Evaluate(Board board)
        {
            CellState winner = board.CheckWinner();

            if (winner == AI_MARK)
                return 10;
            else if (winner == HUMAN_MARK)
                return -10;
            else
                return 0; // Tie or game ongoing (should only be called on terminal states)
        }

        // The main recursive Minimax function
        private static int CalculateScore(Board board, CellState playerMark)
        {
            int score = Evaluate(board);

            // Base cases: if AI wins (+10), Human wins (-10), or it's a tie (0)
            if (score != 0 || board.GetAvailableMoves().Count == 0)
            {
                return score;
            }

            // Maximizing Player (AI)
            if (playerMark == AI_MARK)
            {
                int bestValue = int.MinValue;
                foreach (var move in board.GetAvailableMoves())
                {
                    // Create hypothetical board state
                    Board newBoard = board.Clone();
                    newBoard.Grid[move.Row, move.Col] = AI_MARK;

                    // Recurse: AI maximizes, so call Minimax for the Human (Minimizing) player
                    bestValue = Math.Max(bestValue, CalculateScore(newBoard, HUMAN_MARK));
                }
                return bestValue;
            }
            // Minimizing Player (Human)
            else // playerMark == HUMAN_MARK
            {
                int bestValue = int.MaxValue;
                foreach (var move in board.GetAvailableMoves())
                {
                    // Create hypothetical board state
                    Board newBoard = board.Clone();
                    newBoard.Grid[move.Row, move.Col] = HUMAN_MARK;

                    // Recurse: Human minimizes AI's score, so call Minimax for the AI (Maximizing) player
                    bestValue = Math.Min(bestValue, CalculateScore(newBoard, AI_MARK));
                }
                return bestValue;
            }
        }

        // Function to find the optimal move using Minimax
        public static Move FindBestMove(Board board)
        {
            int bestValue = int.MinValue;
            Move bestMove = new Move(-1, -1);

            // Iterate over all available moves to find the one with the highest Minimax score
            foreach (var move in board.GetAvailableMoves())
            {
                Board newBoard = board.Clone();
                newBoard.Grid[move.Row, move.Col] = AI_MARK;

                // Minimax score for this move (Assuming the opponent plays optimally next)
                int moveValue = CalculateScore(newBoard, HUMAN_MARK);

                if (moveValue > bestValue)
                {
                    bestValue = moveValue;
                    bestMove = move;
                }
            }
            return bestMove;
        }
    }
}
