using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicTacToeWPF.Models
{
    // A simple structure to represent a move
    public struct Move
    {
        public int Row { get; set; }
        public int Col { get; set; }

        public Move(int row, int col)
        {
            Row = row;
            Col = col;
        }
    }
}
