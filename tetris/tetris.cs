using System;
using System.Linq.Expressions;
using System.Diagnostics;
class Program
{
    
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Stopwatch timer = Stopwatch.StartNew();

        Logica logica = new Logica();
        logica.Spawnpreview();
        logica.Spawnboard(logica.nextPiece);

        Console.Clear();

        Console.CursorVisible = false;
        Thread inputThread = new Thread(() =>
        {
            while (true)
            {
                ConsoleKey key = Console.ReadKey(true).Key;
                if (key == ConsoleKey.LeftArrow)  logica.MovePiece(-1);
                if (key == ConsoleKey.RightArrow) logica.MovePiece(1);
                if (key == ConsoleKey.DownArrow)  logica.MovePieceDown();
                if (key == ConsoleKey.UpArrow)    logica.currentPiece = Logica.Rotate(logica.currentPiece);
                if (key == ConsoleKey.C)          logica.ChangePiece();
            }
        });
        inputThread.IsBackground = true;
        inputThread.Start();
        
        while (true) // don't forget the game loop
        {
            Thread.Sleep(500);
            logica.MovePieceDown();
            double seconds = timer.Elapsed.TotalSeconds;
            logica.Render();     
        }
        

    }
}