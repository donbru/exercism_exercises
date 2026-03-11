using System;
using System.Globalization;
using System.Runtime.CompilerServices;

public static class GameOfLife
{
    public static int[,] Tick(int[,] matrix)
    {
        //create result matrix that's the same size as the input matrix. Test matrices are square
        //so this assumes a square matrix as input
        int matrixDimension = (int)Math.Sqrt(matrix.Length);  

        var result = new int[matrixDimension, matrixDimension]; 

        //for each element in the matrix, assign an appropriate value in the 
        //resulting matrix. 
        for (int i = 0; i < matrixDimension; i++)
        {
            for (int j = 0; j < matrixDimension; j++)
            {
                result[i, j] = AssignAliveDeadToPosition(matrix, matrixDimension, i, j); 
            }
        }

        return result; 
    }

    private static int AssignAliveDeadToPosition(int[,] matrix, int matrixDimension, int rowIndex, int colIndex)
    {
        int?[] neighborValues = new int?[8];
        int? aliveNeighborCount = 0;
        bool isCurrentCellAlive = matrix[rowIndex, colIndex] == 1;

        //GetNeighborValue will return null for any non-existent positions, 0 for dead, 1 for alive.

        //Determine non-existent/alive/dead cells in the row above the current cell
        neighborValues[0] = GetNeighborValue(matrix, matrixDimension, rowIndex - 1, colIndex - 1);
        neighborValues[1] = GetNeighborValue(matrix, matrixDimension, rowIndex - 1, colIndex);
        neighborValues[2] = GetNeighborValue(matrix, matrixDimension, rowIndex - 1, colIndex + 1);

        //Determine non-existent/alive/dead in the row of the current cell, excluding the current cell
        neighborValues[3] = GetNeighborValue(matrix, matrixDimension, rowIndex, colIndex - 1);
        neighborValues[4] = GetNeighborValue(matrix, matrixDimension, rowIndex, colIndex + 1);

        //Determine non-existent/alive/dead in the row below the current cell
        neighborValues[5] = GetNeighborValue(matrix, matrixDimension, rowIndex + 1, colIndex - 1);
        neighborValues[6] = GetNeighborValue(matrix, matrixDimension, rowIndex + 1, colIndex);
        neighborValues[7] = GetNeighborValue(matrix, matrixDimension, rowIndex + 1, colIndex + 1);

        foreach (int? val in neighborValues)
        {
            //all that matters is the count of alive cells per the rules
            if (val == 1)
                aliveNeighborCount++;
        }

        //alive cell, plus two or three adjacent alive cells, keeps it alive
        if (isCurrentCellAlive && (aliveNeighborCount == 2 || aliveNeighborCount == 3))
            return 1;

        //dead cell with exactly 3 adjacent alive cells sets that cell to be alive.
        if (!isCurrentCellAlive && aliveNeighborCount == 3)
            return 1;

        //all other conditions cause the cell to turn or remain dead. 
        return 0;
    }

    private static int? GetNeighborValue(int[,] matrix, int matrixDimension, int rowIndex, int colIndex)
    {
        //trying to index a row outside the matrix? 
        if (rowIndex < 0 || rowIndex >= matrixDimension)
            return null; 

        //trying to index a column outside the matrix? 
        if (colIndex < 0 || colIndex >= matrixDimension)
            return null; 

        return matrix[rowIndex, colIndex]; 
    }

}
