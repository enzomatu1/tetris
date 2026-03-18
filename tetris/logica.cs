public class Logica

{   
    int currentRow = 0;
    int currentCol = 0;
    public int[,] currentPiece;
    public int[,] nextPiece;
    Matriz matriz = new Matriz();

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
}