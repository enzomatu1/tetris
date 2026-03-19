using System.IO.Pipelines;

public class Logica

{   
    public int[,]? heldPiece = null;
    bool canHold = true;
    public double seconds = 0;
    int currentRow = 0;
    int currentCol = 0;
    public int[,]? currentPiece;
    public int[,]? nextPiece;
    Matriz matriz = new Matriz();
    public double score = 0;
    public void Spawnpreview()
    {
        int[][,] allPieces = { Blocos.square, Blocos.line, Blocos.T, Blocos.lL, Blocos.lR, Blocos.fuckassR, Blocos.fuckassL };
        Random rng = new Random();
        int[,] SpawnPiece()
        {
            int index = rng.Next(allPieces.Length);
            return allPieces[index];
        }
        nextPiece = SpawnPiece();
    }
    public void Spawnboard(int[,] nextPiece)
    {
        currentPiece = nextPiece;
        Spawnpreview();
        currentRow = 0;
        currentCol = matriz.width / 2;
        
    }
    public void MovePieceDown()
    {
        if (Collision(currentRow + 1, currentCol, currentPiece)) currentRow++;
        else LockPiece();
    }
    public void MovePiece(int direction)
    {
        if (Collision(currentRow, currentCol + direction, currentPiece)) currentCol += direction;
    }
    public void ChangePiece()
    {
        if (!canHold) return;
        if (heldPiece == null)
        {
            heldPiece = currentPiece;
            Spawnboard(nextPiece);
        }
        else
        {
            int[,] temp = heldPiece;
            heldPiece = currentPiece;
            currentPiece = temp;
            currentRow = 0;
            currentCol = matriz.width / 2;
        }
        for (int r = 0; r < heldPiece.GetLength(0); r++)
            for (int c = 0; c < heldPiece.GetLength(1); c++)
                matriz.gridC[r, c] = heldPiece[r, c];

        canHold = false;

    }
    public bool Collision(int nrow, int ncol, int[,] peca)
    {
        for (int row = 0; row < peca.GetLength(0); row++)
        {
            for (int col = 0; col < peca.GetLength(1); col++)
            {
                if (peca[row, col] == 0) continue; 

                int boardRow = nrow + row;
                int boardCol = ncol + col;

                if (boardRow >= matriz.height) return false; 
                if (boardCol < 0 || boardCol >= matriz.width) return false; 
                if (matriz.grid[boardRow, boardCol] != 0) return false;
            }
        }
    return true;
    }
    public void LockPiece()
    {
        for (int row = 0; row < currentPiece.GetLength(0); row++)
        {
            for (int col = 0; col < currentPiece.GetLength(1); col++)
            {
                if (currentPiece[row, col] == 0) continue;
                matriz.grid[currentRow + row, currentCol + col] = 1;
            }
        }
        canHold = true;
        ClearLines(seconds);
        Spawnboard(nextPiece);
    }


    public static int[,] Rotate(int[,] piece)
    {
        int rows = piece.GetLength(0);
        int cols = piece.GetLength(1);

        int[,] rotated = new int[cols, rows];

        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < cols; x++)
            {
                rotated[x, rows - 1 - y] = piece[y, x];
            }
        }

        return rotated;
    }
    public void Render()
    {
        // step 1 - copy the real grid
        int[,] frame = (int[,])matriz.grid.Clone();

        // step 2 - draw the falling piece onto the copy
        for (int row = 0; row < currentPiece.GetLength(0); row++)
        {
            for (int col = 0; col < currentPiece.GetLength(1); col++)
            {
                if (currentPiece[row, col] == 0) continue;
                frame[currentRow + row, currentCol + col] = 1;
            }
        }

        Console.SetCursorPosition(0, 0); 
        for (int row = 0; row < matriz.height; row++)
        {
            for (int col = 0; col < matriz.width; col++) Console.Write(frame[row, col] == 1 ? "■" : "□");
            if (row < 4)
            {
                Console.Write("   ");
                for (int col = 0; col < 4; col++) Console.Write(matriz.gridP[row, col] == 1 ? "■" : "□");
            }
            if (row >= 6 && row < 10)
            {
                Console.Write("   ");
                for (int col = 0; col < 4; col++) Console.Write(matriz.gridC[row - 6, col] == 1 ? "■" : "□");
            }
            Console.WriteLine();
            
        }
        Console.WriteLine($"Score: {(int)score}");
    }
    public double ClearLines(double seconds)
    {
        int count = 0;
        for (int row = matriz.height - 1; row >= 0; row--)
        {
            bool full = true;
            for (int col = 0; col < matriz.width; col++)
            {
                if (matriz.grid[row, col] == 0) { full = false; break; }
            }

            if (full)
            {
                for (int r = row; r > 0; r--)
                    for (int col = 0; col < matriz.width; col++)
                        matriz.grid[r, col] = matriz.grid[r - 1, col];
                for (int col = 0; col < matriz.width; col++)
                    matriz.grid[0, col] = 0;
                row++;
                count++;
            }
        }
        
        if (count > 0) return score += seconds * count;
        else return 0;
    }
}