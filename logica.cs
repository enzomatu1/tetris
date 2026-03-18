public class Logica

{
    Board board = new Board();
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
        currentCol = board.width / 2;
        
    }
    public void Collision(int nrow, int ncol, int[,] peca)
    {
        
    }
    public void lockPiece()
    {
        
    }
    public void MovePieceDown()
    {
        //////////////////////////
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