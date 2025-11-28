using System;

public static class GameOfLife
{
    public static int[,] Tick(int[,] matrix)
    {
        int rows = matrix.GetLength(0);
        int cols = matrix.GetLength(1);
        
        int[,] nextGeneration = new int[rows, cols];

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                int liveNeighbors = CountLiveNeighbors(matrix, i, j, rows, cols);

                if (matrix[i, j] == 1) 
                {
                    if (liveNeighbors == 2 || liveNeighbors == 3)
                    {
                        nextGeneration[i, j] = 1;
                    }
                    else
                    {
                        nextGeneration[i, j] = 0;
                    }
                }
                else 
                {
                    if (liveNeighbors == 3)
                    {
                        nextGeneration[i, j] = 1;
                    }
                    else
                    {
                        nextGeneration[i, j] = 0;
                    }
                }
            }
        }

        return nextGeneration;
    }

    private static int CountLiveNeighbors(int[,] matrix, int currentRow, int currentCol, int totalRows, int totalCols)
    {
        int count = 0;

        for (int i = -1; i <= 1; i++)
        {
            for (int j = -1; j <= 1; j++)
            {
                if (i == 0 && j == 0)
                    continue;

                int neighborRow = currentRow + i;
                int neighborCol = currentCol + j;

                if (neighborRow >= 0 && neighborRow < totalRows && 
                    neighborCol >= 0 && neighborCol < totalCols)
                {
                    count += matrix[neighborRow, neighborCol];
                }
            }
        }

        return count;
    }
}