using System;
using System.Linq.Expressions;

class Program
{
    
    static void Main(string[] args)
    {
        Logica logica = new Logica();
        int[][,] allPieces = { Blocos.square, Blocos.line, Blocos.T, Blocos.lL, Blocos.lR, Blocos.fuckassR, Blocos.fuckassL };
        Random rng = new Random();
        int index = rng.Next(allPieces.Length);
        int[,] piece = allPieces[index];

        for (int row = 0; row < piece.GetLength(0); row++)
        {
            for (int col = 0; col < piece.GetLength(1); col++)
            {
                Console.Write(piece[row, col] == 1 ? "X" : "‎");
            }
            Console.WriteLine();
        }
        logica.Spawnpreview();
        logica.Spawnboard(logica.nextPiece);
        Thread inputThread = new Thread(() =>
        {
            while (true)
            {
                ConsoleKey key = Console.ReadKey(true).Key;
                if (key == ConsoleKey.LeftArrow)  logica.MovePiece(-1);
                if (key == ConsoleKey.RightArrow) logica.MovePiece(1);
                if (key == ConsoleKey.DownArrow)  logica.MovePieceDown();
                if (key == ConsoleKey.UpArrow)    logica.currentPiece = Logica.Rotate(logica.currentPiece);
            }
        });
        inputThread.IsBackground = true;
        inputThread.Start();
        
        while (true) // don't forget the game loop
        {
            Thread.Sleep(500);
            logica.MovePieceDown();
        }
        

    }
}