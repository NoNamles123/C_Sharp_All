using System;
using BLL.Logic;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HW_4._1.Tasks
{
    public class Task1
    {
        public static void Run()
        {
            try
            {
                Console.WriteLine("Welcome to Tic Tac Toe!");
                Console.WriteLine();
                Console.WriteLine("Choose who you play against:");
                Console.WriteLine("1. Computer");
                Console.WriteLine("2. Friend");
                int mode = int.Parse(Console.ReadLine());
                if (mode != 1 && mode != 2)
                {
                    throw new ArgumentException("Invalid game mode!");
                }
                Console.WriteLine();
                Console.WriteLine("Choose your symbol (X or O):");
                char playerSymbol = char.ToUpper(Console.ReadKey().KeyChar);
                Console.WriteLine();
                if (playerSymbol != 'X' && playerSymbol != 'O')
                {
                    throw new ArgumentException("Invalid symbol!");
                }

                TicTacToe game = new TicTacToe(playerSymbol);

                while (true)
                {
                    Console.Clear();
                    PrintBoard(game.board);

                    if (mode == 2 || game.currentPlayer == game.player)
                    {
                        Console.WriteLine($"{game.currentPlayer}'s turn. Enter row and column (0-2):");

                        int row;
                        int col;

                        if (!int.TryParse(Console.ReadLine(), out row) ||
                            !int.TryParse(Console.ReadLine(), out col))
                        {
                            Console.WriteLine("Invalid input. Enter a number!");
                            Console.ReadKey();
                            continue;
                        }

                        if (!game.MakeMove(row, col))
                        {
                            Console.WriteLine("Invalid move. Try again.");
                            Console.ReadKey();
                            continue;
                        }
                    }
                    else
                    {
                        game.ComputerMove();
                    }

                    if (game.CheckWin())
                    {
                        Console.Clear();
                        PrintBoard(game.board);
                        Console.WriteLine($"{game.currentPlayer} wins!");
                        break;
                    }

                    if (game.CheckDraw())
                    {
                        Console.Clear();
                        PrintBoard(game.board);
                        Console.WriteLine("It's a draw!");
                        break;
                    }

                    game.SwitchPlayer();
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Invalid input. Enter a number!");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Number is too large!");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        public static void PrintBoard(char[,] board)
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    Console.Write(board[i, j]);
                    if (j < 2) Console.Write("|");
                }
                Console.WriteLine();
                if (i < 2) Console.WriteLine("-----");
            }
        }
    }
}