using System.Collections.Generic;

public static class PascalsTriangle
{
    public static IEnumerable<IEnumerable<int>> Calculate(int rows)
    {
        var triangle = new List<List<int>>();

        for (int r = 0; r < rows; r++)
        {
            var currentRow = new List<int>();

            for (int c = 0; c <= r; c++)
            {
                if (c == 0 || c == r)
                {
                    currentRow.Add(1);
                }
                else
                {
                    int value = triangle[r - 1][c - 1] + triangle[r - 1][c];
                    currentRow.Add(value);
                }
            }

            triangle.Add(currentRow);
        }

        return triangle;
    }
}