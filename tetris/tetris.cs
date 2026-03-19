using System;
using System.Linq.Expressions;
using System.Diagnostics;
class Program
{
    
    static void Main(string[] args)
    {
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
            }
        });
        inputThread.IsBackground = true;
        inputThread.Start();
        
        while (true) // don't forget the game loop
        {
            Thread.Sleep(500);
            logica.MovePieceDown();
            logica.Render();
            double seconds = timer.Elapsed.TotalSeconds;
            logica.ClearLines(seconds);
        }
        

    }
}