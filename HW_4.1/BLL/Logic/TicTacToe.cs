using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Logic
{
    public class TicTacToe
    {
        private Random random = new Random();
        public char[,] board = new char[3, 3];
        public char currentPlayer;
        public char player;
        public char Bot;
        public TicTacToe(char player)
        {
            this.player = player;
            Bot = player == 'X' ? 'O' : 'X';
            currentPlayer = random.Next(0, 2) == 0 ? 'X' : 'O';
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    board[i, j] = ' ';
                }
            }
        }
        public bool MakeMove(int row, int col)
        {
            if (row < 0 || row > 2 || col < 0 || col > 2)
            {
                return false;
            }

            if (board[row, col] != ' ')
            {
                return false;
            }

            board[row, col] = currentPlayer;
            return true;
        }
        public void SwitchPlayer()
        {
            currentPlayer = currentPlayer == 'X' ? 'O' : 'X';
        }
        public void ComputerMove()
        {
            int row;
            int col;
            do
            {
                row = random.Next(0, 3);
                col = random.Next(0, 3);
            }
            while (!MakeMove(row, col));
        }
        public bool CheckWin()
        {
            for (int i = 0; i < 3; i++)
            {
                if (board[i, 0] == currentPlayer && board[i, 1] == currentPlayer && board[i, 2] == currentPlayer)
                {
                    return true;
                }
                if (board[0, i] == currentPlayer && board[1, i] == currentPlayer && board[2, i] == currentPlayer)
                {
                    return true;
                }
                if (board[0, 0] == currentPlayer && board[1, 1] == currentPlayer && board[2, 2] == currentPlayer)
                {
                    return true;
                }
                if (board[0, 2] == currentPlayer && board[1, 1] == currentPlayer && board[2, 0] == currentPlayer)
                {
                    return true;
                }

            }
            return false;
        }
        public bool CheckDraw()
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (board[i, j] == ' ')
                    {
                        return false;
                    }
                }
            }
            return true;
        }
    }
}


