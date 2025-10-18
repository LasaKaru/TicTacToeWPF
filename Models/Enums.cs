using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicTacToeWPF.Models
{
    // Represents the state of a single cell on the board
    public enum CellState
    {
        Empty,
        X, // Human player (Maximizer in some contexts, depends on who starts)
        O  // AI player (Minimizer in some contexts, depends on who starts)
    }

    // Represents the two players
    public enum Player
    {
        Human,
        AI
    }
}
