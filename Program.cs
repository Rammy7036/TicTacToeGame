using System;

class TicTacToe
{
    static char[] board = new char[9];
    static char currentPlayer = 'X';

    static void Main()
    {
        InitBoard();
        while (true)
        {
            Console.Clear();
            PrintBoard();
            Console.WriteLine($"Player {currentPlayer}, enter position (1-9):");

            if (!int.TryParse(Console.ReadLine(), out int pos) || pos < 1 || pos > 9)
            {
                Console.WriteLine("Invalid input. Press any key to continue...");
                Console.ReadKey();
                continue;
            }

            pos -= 1;
            if (board[pos] != ' ')
            {
                Console.WriteLine("Cell already taken. Press any key to continue...");
                Console.ReadKey();
                continue;
            }

            board[pos] = currentPlayer;

            if (CheckWin(currentPlayer))
            {
                Console.Clear();
                PrintBoard();
                Console.WriteLine($"Player {currentPlayer} wins!");
                break;
            }

            if (IsBoardFull())
            {
                Console.Clear();
                PrintBoard();
                Console.WriteLine("It's a tie!");
                break;
            }

            currentPlayer = (currentPlayer == 'X') ? 'O' : 'X';
        }

        Console.WriteLine("Game over. Press any key to exit.");
        Console.ReadKey();
    }

    static void InitBoard()
    {
        for (int i = 0; i < 9; i++) board[i] = ' ';
    }

    static void PrintBoard()
    {
        Console.WriteLine(" {0} | {1} | {2} ", board[0], board[1], board[2]);
        Console.WriteLine("---+---+---");
        Console.WriteLine(" {0} | {1} | {2} ", board[3], board[4], board[5]);
        Console.WriteLine("---+---+---");
        Console.WriteLine(" {0} | {1} | {2} ", board[6], board[7], board[8]);
        Console.WriteLine();
    }

    static bool CheckWin(char p)
    {
        int[,] wins = {
            {0,1,2}, {3,4,5}, {6,7,8}, // rows
            {0,3,6}, {1,4,7}, {2,5,8}, // cols
            {0,4,8}, {2,4,6}           // diags
        };

        for (int i = 0; i < wins.GetLength(0); i++)
        {
            if (board[wins[i,0]] == p && board[wins[i,1]] == p && board[wins[i,2]] == p)
                return true;
        }
        return false;
    }

    static bool IsBoardFull()
    {
        foreach (char c in board)
            if (c == ' ') return false;
        return true;
    }
}
