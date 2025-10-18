using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TicTacToeWPF.Models;

namespace TicTacToeWPF.Controllers
{
    public class GameController
    {
        public Board GameBoard { get; private set; }
        public Player CurrentPlayer { get; private set; }

        public delegate void BoardUpdatedEventHandler(int row, int col, CellState mark);
        public event BoardUpdatedEventHandler BoardUpdated;

        public delegate void GameStatusEventHandler(string message);
        public event GameStatusEventHandler GameStatusUpdated;

        public delegate void GameFinishedEventHandler(CellState winner);
        public event GameFinishedEventHandler GameFinished;

        public GameController()
        {
            GameBoard = new Board();
            StartNewGame();
        }

        public void StartNewGame()
        {
            GameBoard.Reset();
            CurrentPlayer = Player.Human; // Human (X) starts first
            GameStatusUpdated?.Invoke("Game Started! Your turn (X).");
            // NOTE: In a real app, you'd reset the UI here too.
        }

        public void ProcessHumanMove(int row, int col)
        {
            if (CurrentPlayer != Player.Human) return;
            if (GameBoard.Grid[row, col] != CellState.Empty) return;

            Move move = new Move(row, col);

            if (GameBoard.TryMakeMove(move, CellState.X))
            {
                BoardUpdated?.Invoke(row, col, CellState.X);
                CheckGameEnd();

                if (GameBoard.CheckWinner() == CellState.Empty && GameBoard.GetAvailableMoves().Count > 0)
                {
                    CurrentPlayer = Player.AI;
                    GameStatusUpdated?.Invoke("AI's turn (O)...");
                    // Important: The UI should then call ProcessAIMove
                }
            }
        }

        // This should be called by the View *after* ProcessHumanMove and *if* it's the AI's turn
        public void ProcessAIMove()
        {
            if (CurrentPlayer != Player.AI) return;

            // 1. Get the best move from Minimax
            Move bestMove = Minimax.FindBestMove(GameBoard);

            // 2. Apply the move to the board
            if (GameBoard.TryMakeMove(bestMove, CellState.O))
            {
                BoardUpdated?.Invoke(bestMove.Row, bestMove.Col, CellState.O);
                CheckGameEnd();

                if (GameBoard.CheckWinner() == CellState.Empty && GameBoard.GetAvailableMoves().Count > 0)
                {
                    CurrentPlayer = Player.Human;
                    GameStatusUpdated?.Invoke("Your turn (X).");
                }
            }
        }

        private void CheckGameEnd()
        {
            CellState winner = GameBoard.CheckWinner();
            if (winner != CellState.Empty)
            {
                string message = winner == CellState.X ? "You Win!" : "AI Wins!";
                GameStatusUpdated?.Invoke(message);
                GameFinished?.Invoke(winner);
                CurrentPlayer = (Player)(-1); // Indicate game is over
            }
            else if (GameBoard.GetAvailableMoves().Count == 0)
            {
                GameStatusUpdated?.Invoke("It's a Draw!");
                GameFinished?.Invoke(CellState.Empty);
                CurrentPlayer = (Player)(-1); // Indicate game is over
            }
        }
    }
}
